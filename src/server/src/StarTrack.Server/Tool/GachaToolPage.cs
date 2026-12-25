namespace StarTrack.Server.Tool;

/// <summary>The one-document <c>/tool/gacha</c> page; it only reads <c>/tool/gacha.json</c>.</summary>
internal static class GachaToolPage
{
    public const string Html = """
        <!doctype html>
        <html lang="zh-CN">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>星之轨迹 · 招募排期</title>
        <style>
        :root { color-scheme: dark; --bg:#0d1117; --panel:#161b22; --line:#262d38;
          --text:#dfe6f0; --muted:#8b96a8; --accent:#6ea8fe; --on:#3fb950; --warn:#d29922; }
        * { box-sizing:border-box; }
        body { margin:0; background:var(--bg); color:var(--text);
          font:14px/1.6 "Segoe UI","Microsoft YaHei",system-ui,sans-serif; }
        .wrap { max-width:1280px; margin:0 auto; padding:28px 20px 60px; }
        h1 { margin:0 0 6px; font-size:22px; }
        .sub { margin:0; color:var(--muted); font-size:13px; }
        .cards { display:grid; grid-template-columns:repeat(auto-fit,minmax(160px,1fr));
          gap:12px; margin:20px 0 16px; }
        .card { background:var(--panel); border:1px solid var(--line); border-radius:10px;
          padding:12px 14px; min-width:0; }
        .card .k { color:var(--muted); font-size:12px; }
        .card .v { font-size:18px; font-weight:600; overflow-wrap:anywhere; }
        .toolbar { display:flex; gap:8px; align-items:center; margin-bottom:12px; }
        button { font:inherit; color:var(--text); background:var(--panel); border:1px solid var(--line);
          border-radius:8px; padding:7px 12px; cursor:pointer; }
        button:hover { border-color:var(--accent); }
        .stamp { color:var(--muted); font-size:12px; margin-left:auto; }
        .notice { border:1px solid #6b4c12; background:#2a2010; color:#e7c46a;
          border-radius:8px; padding:9px 12px; margin-bottom:12px; font-size:13px; }
        .ok { border-color:#2a5c34; background:#12251a; color:#7ee2a0; }
        .table-wrap { background:var(--panel); border:1px solid var(--line); border-radius:10px;
          overflow:auto; margin-bottom:18px; }
        table { width:100%; border-collapse:collapse; }
        th,td { padding:8px 11px; text-align:left; white-space:nowrap;
          border-bottom:1px solid var(--line); }
        th { position:sticky; top:0; background:var(--panel); color:var(--muted);
          font-weight:500; font-size:12px; z-index:1; }
        tbody tr:last-child td { border-bottom:0; }
        tbody tr:hover { background:#1b2230; }
        tr.active td { background:#13233a; }
        td.num { font-variant-numeric:tabular-nums; }
        code { font-family:"Cascadia Mono",Consolas,monospace; font-size:12px; color:#c9d8ff; }
        .pill { display:inline-block; padding:1px 8px; border-radius:999px; font-size:12px;
          border:1px solid transparent; }
        .pill.on { color:var(--on); border-color:#2a5c34; background:#12251a; }
        .pill.warn { color:var(--warn); border-color:#5c4a1a; background:#241d0f; }
        .pill.muted { color:var(--muted); border-color:var(--line); }
        .empty { color:var(--muted); padding:18px 14px; }
        </style>
        </head>
        <body>
        <div class="wrap">
          <h1>招募排期</h1>
          <p class="sub">官方排期 phase → 当前虚拟时钟 → 实际会被 cmd 5 列出的箱子。只读页，不改存档、不改客户端。</p>
          <div class="cards">
            <div class="card"><div class="k">replay</div><div class="v" id="enabled">—</div></div>
            <div class="card"><div class="k">真实 UTC</div><div class="v" id="now">—</div></div>
            <div class="card"><div class="k">排期虚拟时钟</div><div class="v" id="scheduleNow">—</div></div>
            <div class="card"><div class="k">当前 phase</div><div class="v" id="active">—</div></div>
          </div>
          <div class="toolbar">
            <button id="refresh">刷新</button>
            <span class="stamp" id="stamp"></span>
          </div>
          <div id="notice"></div>
          <h2>当前 phase 的箱子</h2>
          <div class="table-wrap"><table>
            <thead><tr><th>box</th><th>类型</th><th>窗口</th><th>盒限/保底</th><th>quest</th>
              <th>4★ section</th><th>3★ 介绍信</th><th>十连附赠</th><th>每日半价</th>
              <th>客户端窗口</th><th>服务端</th></tr></thead>
            <tbody id="activeBoxes"></tbody>
          </table></div>
          <h2>全部 phase</h2>
          <div class="table-wrap"><table>
            <thead><tr><th>id</th><th>名称</th><th>start</th><th>end</th><th>箱子</th></tr></thead>
            <tbody id="phases"></tbody>
          </table></div>
        </div>
        <script>
        const $ = id => document.getElementById(id);
        const esc = value => String(value ?? "").replace(/[&<>"']/g, ch => ({
          "&":"&amp;", "<":"&lt;", ">":"&gt;", '"':"&quot;", "'":"&#39;" }[ch]));
        const typeName = t => ({1:"剧情", 2:"游击士币", 3:"一般", 4:"新手"}[t] || ("type " + t));
        const batchText = bonus => {
          if (!bonus) return "—";
          const parts = [];
          for (const [k,v] of Object.entries(bonus.item || {})) parts.push(`item ${k}×${v}`);
          for (const [k,v] of Object.entries(bonus.currency || {})) parts.push(`cur ${k}×${v}`);
          for (const [k,v] of Object.entries(bonus.role || {})) parts.push(`role ${k}×${v}`);
          return parts.join("<br>") || "—";
        };
        const dailyText = b => {
          if (!b.daily) return `<span class="pill muted">无</span>`;
          const unit = b.daily.priceType === -1 ? "BC" : `item ${b.daily.priceType}`;
          const text = `${b.daily.number}× ${b.daily.price} ${unit}`;
          return b.dailyBlockedByProgress
            ? `${text}<br><span class="pill warn">阶梯价优先</span>`
            : `<span class="pill on">${text}</span>`;
        };
        const boxRow = b => `
          <tr class="${b.serverOpen ? "active" : ""}">
            <td><code>${b.id}</code></td><td>${esc(typeName(b.gachaType))}</td>
            <td>${esc(b.start)}<br>${esc(b.end)}</td>
            <td class="num">${b.limited ? b.boxLimited : "概率"}${b.lastOne ? " / " + b.lastOne : ""}</td>
            <td class="num">${b.unlockQuest || "—"}</td>
            <td>${b.floor ? `<span class="pill on">${b.floorRarities.join("/")}★</span>` : `<span class="pill muted">无</span>`}</td>
            <td>${b.threeStarLetter ? `<span class="pill on">是</span>` : `<span class="pill muted">否</span>`}</td>
            <td>${batchText(b.batchBonus)}</td>
            <td>${dailyText(b)}</td>
            <td>${b.clientOpen ? `<span class="pill muted">窗口内</span>` : `<span class="pill warn">已过期</span>`}</td>
            <td>${b.serverOpen ? `<span class="pill on">可抽</span>` : `<span class="pill muted">不列</span>`}</td>
          </tr>`;
        function render(data) {
          $("enabled").innerHTML = data.enabled
            ? `<span class="pill on">已开启</span>`
            : `<span class="pill muted">关闭</span>`;
          $("now").textContent = new Date(data.now).toLocaleString();
          $("scheduleNow").textContent = new Date(data.scheduleNow).toLocaleString();
          $("active").textContent = data.active ? `${data.active} · ${data.activeName}` : "无";
          $("stamp").textContent = "anchor " + data.anchorUtc + " / start " + data.start;
          $("notice").innerHTML = data.enabled
            ? `<div class="notice ok">replay 已开启；服务端按虚拟时钟列箱，客户端自己的窗口只影响书页高亮。</div>`
            : `<div class="notice">replay 关闭：服务端仍按真实 UTC 开箱。要复刻官方顺序，把 <code>gacha-schedule.json</code> 的 <code>replay.enabled</code> 设为 true，并把 <code>anchor_utc</code> 设成 phase 1 应开始的真实时刻。</div>`;
          const active = data.activeBoxes || [];
          $("activeBoxes").innerHTML = active.length ? active.map(boxRow).join("")
            : `<tr><td colspan="11" class="empty">当前没有激活 phase；下方列出全部排期。</td></tr>`;
          $("phases").innerHTML = data.phases.map(p => `
            <tr class="${p.active ? "active" : ""}">
              <td><code>${esc(p.id)}</code></td><td>${esc(p.name)}</td>
              <td class="num">${esc(p.start)}</td><td class="num">${esc(p.end)}</td>
              <td class="num">${p.boxes.length}</td>
            </tr>`).join("");
        }
        async function load() {
          try {
            const res = await fetch("/tool/gacha.json", { cache: "no-store" });
            if (!res.ok) throw new Error(res.status + " " + res.statusText);
            render(await res.json());
          } catch (err) {
            $("notice").innerHTML = `<div class="notice">读取失败：${esc(err.message)}</div>`;
          }
        }
        $("refresh").onclick = load;
        load();
        </script>
        </body>
        </html>
        """;
}
