namespace StarTrack.Server.Tool;

/// <summary>
/// The lookup page itself, kept as one self-contained document: the server has no static-file
/// pipeline, and a tool page that needs a build step is a tool page nobody opens.
/// </summary>
internal static class AccountToolPage
{
    public const string Html = """
        <!doctype html>
        <html lang="zh-CN">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>星之轨迹 · 账号查询</title>
        <style>
        :root {
          color-scheme: dark;
          --bg: #0d1117;
          --panel: #161b22;
          --line: #262d38;
          --text: #dfe6f0;
          --muted: #8b96a8;
          --accent: #6ea8fe;
          --on: #3fb950;
          --claim: #d29922;
        }
        * { box-sizing: border-box; }
        body { margin: 0; background: var(--bg); color: var(--text);
          font: 14px/1.6 "Segoe UI", "Microsoft YaHei", system-ui, sans-serif; }
        .wrap { max-width: 1180px; margin: 0 auto; padding: 28px 20px 60px; }
        h1 { margin: 0 0 6px; font-size: 22px; letter-spacing: .02em; }
        .sub { margin: 0; color: var(--muted); font-size: 13px; }
        .cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
          gap: 12px; margin: 22px 0 18px; }
        .card { background: var(--panel); border: 1px solid var(--line); border-radius: 10px; padding: 12px 14px; }
        .card .k { color: var(--muted); font-size: 12px; }
        .card .v { font-size: 22px; font-weight: 600; font-variant-numeric: tabular-nums; }
        .toolbar { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin-bottom: 12px; }
        input, select, button { font: inherit; color: var(--text); background: var(--panel);
          border: 1px solid var(--line); border-radius: 8px; padding: 7px 11px; }
        input { flex: 1 1 240px; min-width: 160px; }
        input:focus, select:focus, button:focus { outline: 2px solid var(--accent); outline-offset: 1px; }
        button { cursor: pointer; }
        button:hover { border-color: var(--accent); }
        button.primary { border-color: var(--accent); color: var(--accent); }
        .stamp { color: var(--muted); font-size: 12px; margin-left: auto; }
        .notice { border: 1px solid #6b4c12; background: #2a2010; color: #e7c46a;
          border-radius: 8px; padding: 9px 12px; margin-bottom: 12px; font-size: 13px; }
        .table-wrap { background: var(--panel); border: 1px solid var(--line); border-radius: 10px; overflow: auto; }
        table { width: 100%; border-collapse: collapse; }
        th, td { padding: 9px 12px; text-align: left; white-space: nowrap; border-bottom: 1px solid var(--line); }
        th { position: sticky; top: 0; background: var(--panel); color: var(--muted);
          font-weight: 500; font-size: 12px; z-index: 1; }
        tbody tr:last-child td { border-bottom: 0; }
        tbody tr:hover { background: #1b2230; }
        td.num { font-variant-numeric: tabular-nums; }
        code { font-family: "Cascadia Mono", Consolas, monospace; font-size: 13px; color: #c9d8ff; }
        .pill { display: inline-block; padding: 1px 8px; border-radius: 999px; font-size: 12px;
          border: 1px solid transparent; }
        .pill.on { color: var(--on); border-color: #2a5c34; background: #12251a; }
        .pill.claim { color: var(--claim); border-color: #5c4a1a; background: #241d0f; }
        .pill.locked { color: var(--accent); border-color: #2b4570; background: #101a2b; }
        .pill.muted { color: var(--muted); border-color: var(--line); }
        .ops { display: flex; gap: 6px; }
        .ops button { padding: 3px 9px; font-size: 12px; }
        dialog { border: 1px solid var(--line); border-radius: 12px; background: var(--panel);
          color: var(--text); width: min(720px, calc(100vw - 32px)); padding: 0; }
        dialog::backdrop { background: rgba(0, 0, 0, .6); }
        .sheet-head { display: flex; align-items: center; justify-content: space-between; gap: 12px;
          padding: 14px 18px; border-bottom: 1px solid var(--line); }
        .sheet-head h2 { margin: 0; font-size: 16px; font-weight: 600; }
        .sheet-body { padding: 14px 18px 18px; }
        .sheet-hint { margin: 0 0 12px; color: var(--muted); font-size: 13px; }
        .mark-new { display: flex; gap: 8px; margin-bottom: 14px; }
        .mark-new input { flex: 1; }
        .mark-list { display: flex; flex-direction: column; gap: 8px; max-height: 340px; overflow: auto; }
        .mark { display: flex; align-items: center; gap: 10px; border: 1px solid var(--line);
          border-radius: 8px; padding: 8px 10px; }
        .mark .info { flex: 1; min-width: 0; }
        .mark .label { font-weight: 500; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .mark .meta { color: var(--muted); font-size: 12px; }
        .mark .ops { flex: none; }
        .mark-empty { margin: 0; padding: 22px 12px; text-align: center; color: var(--muted);
          border: 1px dashed var(--line); border-radius: 8px; }
        .empty { margin: 0; padding: 34px 16px; text-align: center; color: var(--muted); }
        .toast { position: fixed; left: 50%; bottom: 28px; transform: translateX(-50%) translateY(12px);
          background: #1f6feb; color: #fff; padding: 8px 16px; border-radius: 8px; opacity: 0;
          pointer-events: none; transition: opacity .18s, transform .18s; font-size: 13px; }
        .toast.show { opacity: 1; transform: translateX(-50%) translateY(0); }
        .toast.bad { background: #b62324; }
        .hidden { display: none; }
        </style>
        </head>
        <body>
        <div class="wrap">
          <h1>账号查询</h1>
          <p class="sub">随服务端启动自动挂载 · 数据来自存档数据库 · 密码只保存 PBKDF2 散列，无法查看，忘了就用「改密码」重设</p>

          <section class="cards">
            <div class="card"><div class="k">账号总数</div><div class="v" id="stat-total">—</div></div>
            <div class="card"><div class="k">当前在线</div><div class="v" id="stat-online">—</div></div>
            <div class="card"><div class="k">有存档</div><div class="v" id="stat-save">—</div></div>
            <div class="card"><div class="k">仅领取过密码</div><div class="v" id="stat-credential">—</div></div>
          </section>

          <div id="notice" class="notice hidden"></div>

          <section class="toolbar">
            <input id="search" type="search" placeholder="搜索账号名…" autocomplete="off" spellcheck="false">
            <select id="filter">
              <option value="all">全部账号</option>
              <option value="online">只看在线</option>
              <option value="save">只看有存档</option>
              <option value="claim">只看免密认领</option>
              <option value="credential">只看已设密码</option>
            </select>
            <button id="refresh" class="primary">刷新</button>
            <button id="copy-all">复制账号名</button>
            <span class="stamp" id="stamp"></span>
          </section>

          <div class="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>账号</th><th>状态</th><th>等级</th><th>角色</th><th>米拉</th><th>现金</th>
                  <th>战斗（胜/总）</th><th>最后存档</th><th>首次登录</th><th>操作</th>
                </tr>
              </thead>
              <tbody id="rows"></tbody>
            </table>
            <p class="empty hidden" id="empty"></p>
          </div>
        </div>
        <dialog id="mark-dialog">
          <div class="sheet-head">
            <h2>存档标记 · <code id="mark-account"></code></h2>
            <button id="mark-close">关闭</button>
          </div>
          <div class="sheet-body">
            <p class="sheet-hint">「标记」保存该账号此刻的完整存档（在线时取内存里的最新状态）。「回滚」会覆盖当前存档；客户端请退出到登录界面或重启一次，才能看到回滚后的进度。</p>
            <div class="mark-new">
              <input id="mark-label" maxlength="64" placeholder="标签（留空自动用时间）" autocomplete="off">
              <button id="mark-create" class="primary">标记当前存档</button>
            </div>
            <div class="mark-list" id="mark-list"></div>
          </div>
        </dialog>
        <div class="toast" id="toast"></div>
        <script>
        const state = {
          accounts: [],
          databaseEnabled: true,
          databasePath: null,
          query: '',
          filter: 'all',
          loadedAt: null,
        };

        const $ = (id) => document.getElementById(id);
        const esc = (value) => String(value).replace(/[&<>"']/g, (ch) => ({
          '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;',
        }[ch]));
        const fmtTime = (seconds) => seconds
          ? new Date(seconds * 1000).toLocaleString('zh-CN', { hour12: false })
          : '—';
        const fmtNumber = (value) => Number(value || 0).toLocaleString('zh-CN');

        function statusOf(account) {
          if (account.online) return { text: '在线', cls: 'on', group: 'online' };
          if (account.hasSave && !account.hasCredential) return { text: '免密认领', cls: 'claim', group: 'claim' };
          if (account.hasCredential) return { text: '已设密码', cls: 'locked', group: 'credential' };
          return { text: '仅登录过', cls: 'muted', group: 'other' };
        }

        function matches(account) {
          if (state.filter === 'online' && !account.online) return false;
          if (state.filter === 'save' && !account.hasSave) return false;
          if (state.filter === 'claim' && !(account.hasSave && !account.hasCredential)) return false;
          if (state.filter === 'credential' && !account.hasCredential) return false;
          return !state.query || account.account.toLowerCase().includes(state.query);
        }

        function render() {
          const total = state.accounts.length;
          const online = state.accounts.filter((account) => account.online).length;
          const saved = state.accounts.filter((account) => account.hasSave).length;
          const claimed = state.accounts.filter((account) => account.hasCredential && !account.hasSave).length;
          $('stat-total').textContent = total;
          $('stat-online').textContent = online;
          $('stat-save').textContent = saved;
          $('stat-credential').textContent = claimed;

          const notice = $('notice');
          if (!state.databaseEnabled) {
            notice.textContent = '存档数据库未启用（Saves:Database 为空）：这里只能看到当前在线的账号，重启后记录仍会丢失。';
            notice.classList.remove('hidden');
          } else {
            notice.classList.add('hidden');
          }

          const visible = state.accounts.filter(matches);
          $('rows').innerHTML = visible.map((account) => {
            const status = statusOf(account);
            const level = account.hasSave ? account.playerLevel : '—';
            const roles = account.hasSave ? account.roleCount : '—';
            return '<tr>' +
              '<td><code>' + esc(account.account) + '</code></td>' +
              '<td><span class="pill ' + status.cls + '">' + status.text + '</span></td>' +
              '<td class="num">' + level + '</td>' +
              '<td class="num">' + roles + '</td>' +
              '<td class="num">' + (account.hasSave ? fmtNumber(account.mira) : '—') + '</td>' +
              '<td class="num">' + (account.hasSave ? fmtNumber(account.cash) : '—') + '</td>' +
              '<td class="num">' + (account.hasSave ? account.combatVictories + ' / ' + account.combatTimes : '—') + '</td>' +
              '<td>' + fmtTime(account.updatedAt) + '</td>' +
              '<td>' + fmtTime(account.credentialSetAt) + '</td>' +
              '<td><div class="ops">' +
                '<button data-act="marks" data-account="' + esc(account.account) + '">标记</button>' +
                '<button data-act="copy" data-account="' + esc(account.account) + '">复制</button>' +
                '<button data-act="reset" data-account="' + esc(account.account) + '">改密码</button>' +
                '<button data-act="clone" data-account="' + esc(account.account) + '">克隆</button>' +
              '</div></td>' +
            '</tr>';
          }).join('');

          const empty = $('empty');
          if (visible.length === 0) {
            empty.textContent = total === 0
              ? (state.databaseEnabled
                  ? '还没有任何账号。客户端第一次登录时输入的名字会自动成为账号。'
                  : '当前没有在线账号。')
              : '没有符合筛选条件的账号。';
            empty.classList.remove('hidden');
          } else {
            empty.classList.add('hidden');
          }

          const stamp = $('stamp');
          stamp.textContent = state.loadedAt
            ? '刷新于 ' + state.loadedAt.toLocaleTimeString('zh-CN', { hour12: false }) + ' · 每 10 秒自动刷新'
            : '';
          stamp.title = state.databasePath || '';
        }

        let toastTimer = null;
        function toast(text, bad) {
          const node = $('toast');
          node.textContent = text;
          node.classList.toggle('bad', Boolean(bad));
          node.classList.add('show');
          clearTimeout(toastTimer);
          toastTimer = setTimeout(() => node.classList.remove('show'), 2600);
        }

        async function copyText(text) {
          try {
            if (navigator.clipboard && window.isSecureContext) {
              await navigator.clipboard.writeText(text);
              return true;
            }
          } catch (error) {
            // Fall through to the textarea trick; plain HTTP pages have no clipboard API.
          }
          const area = document.createElement('textarea');
          area.value = text;
          area.style.position = 'fixed';
          area.style.opacity = '0';
          document.body.appendChild(area);
          area.select();
          let ok = false;
          try { ok = document.execCommand('copy'); } catch (error) { ok = false; }
          area.remove();
          return ok;
        }

        async function resetPassword(account) {
          if (!state.databaseEnabled) {
            toast('存档数据库未启用，密码无处保存', true);
            return;
          }
          const password = prompt('给 ' + account + ' 设置新密码（区分大小写，下次登录生效）：');
          if (!password) return;
          if (password.length > 128) {
            toast('新密码最长 128 个字符', true);
            return;
          }
          const again = prompt('再输一次新密码：');
          if (again !== password) {
            toast('两次输入不一致，未修改', true);
            return;
          }
          try {
            const response = await fetch('/tool/accounts/reset', {
              method: 'POST',
              body: new URLSearchParams({ account, password }),
            });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            toast('已重设 ' + account + ' 的密码');
          } catch (error) {
            toast('重置失败：' + error.message, true);
          }
        }

        // Derives another account from this save: same progress, new login, a unique 行动代号.
        async function cloneAccount(from) {
          if (!state.databaseEnabled) {
            toast('存档数据库未启用，无法复制存档', true);
            return;
          }
          const account = prompt('新账号名（登录用，不能已存在）：', from + '_b');
          if (!account) return;
          const name = prompt('新账号的行动代号（游戏里显示的名字，不能和别的账号重复）：', '');
          if (!name) return;
          const password = prompt('新账号的密码（留空用默认密码 titan）：') || '';
          const miraRaw = prompt('米拉数额（留空沿用来源存档）：', '');
          if (miraRaw === null) return;
          try {
            const body = new URLSearchParams({ from, account, name, password });
            if (miraRaw.trim() !== '') body.set('mira', miraRaw.trim());
            const response = await fetch('/tool/accounts/clone', { method: 'POST', body });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            toast('已把 ' + from + ' 克隆为 ' + data.account + '（' + data.name + '）');
            load(false);
          } catch (error) {
            toast('克隆失败：' + error.message, true);
          }
        }

        $('rows').addEventListener('click', (event) => {
          const button = event.target.closest('button[data-act]');
          if (!button) return;
          const account = button.dataset.account;
          if (button.dataset.act === 'copy') {
            copyText(account).then((ok) => toast(ok ? '已复制 ' + account : '复制失败，请手动选中', !ok));
          } else if (button.dataset.act === 'reset') {
            resetPassword(account);
          } else if (button.dataset.act === 'clone') {
            cloneAccount(account);
          } else if (button.dataset.act === 'marks') {
            openMarks(account);
          }
        });

        let markAccount = null;

        function openMarks(account) {
          markAccount = account;
          $('mark-account').textContent = account;
          $('mark-label').value = '';
          const dialog = $('mark-dialog');
          if (!dialog.open) dialog.showModal();
          refreshMarks();
        }

        async function refreshMarks() {
          if (!markAccount) return;
          const list = $('mark-list');
          try {
            const response = await fetch(
              '/tool/accounts/marks?account=' + encodeURIComponent(markAccount),
              { cache: 'no-store' });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            renderMarks(data.marks || []);
          } catch (error) {
            list.innerHTML = '<p class="mark-empty">读取标记失败：' + esc(error.message) + '</p>';
          }
        }

        function renderMarks(marks) {
          const list = $('mark-list');
          if (marks.length === 0) {
            list.innerHTML = '<p class="mark-empty">还没有标记。点上面的按钮保存一份。</p>';
            return;
          }
          list.innerHTML = marks.map((mark) => {
            const meta = mark.readable
              ? 'LV ' + mark.playerLevel + ' · ' + mark.questCount + ' 条任务 · ' + mark.roleCount + ' 名角色'
              : '格式读不了，无法回滚';
            return '<div class="mark">' +
              '<div class="info"><div class="label">' + esc(mark.label || '(无标签)') + '</div>' +
              '<div class="meta">' + fmtTime(mark.createdAt) + ' · ' + meta + '</div></div>' +
              '<div class="ops">' +
                (mark.readable
                  ? '<button data-mark-act="restore" data-mark="' + mark.id +
                    '" data-label="' + esc(mark.label || '') + '">回滚</button>'
                  : '') +
                '<button data-mark-act="delete" data-mark="' + mark.id +
                '" data-label="' + esc(mark.label || '') + '">删除</button>' +
              '</div></div>';
          }).join('');
        }

        async function createMark() {
          if (!markAccount) return;
          const label = $('mark-label').value.trim();
          try {
            const response = await fetch('/tool/accounts/mark', {
              method: 'POST',
              body: new URLSearchParams({ account: markAccount, label }),
            });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            $('mark-label').value = '';
            toast('已标记「' + (data.mark.label || '当前存档') + '」');
            await refreshMarks();
          } catch (error) {
            toast('标记失败：' + error.message, true);
          }
        }

        async function restoreMark(id, label) {
          if (!markAccount) return;
          if (!confirm('回滚到「' + (label || '无标签') + '」？\n该账号的当前存档会被覆盖，这一步不可撤销。')) return;
          try {
            const response = await fetch('/tool/accounts/restore', {
              method: 'POST',
              body: new URLSearchParams({ account: markAccount, mark: String(id) }),
            });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            toast(data.online ? '已回滚；请重启客户端或退回登录界面' : '已回滚到标记');
            load(true);
            await refreshMarks();
          } catch (error) {
            toast('回滚失败：' + error.message, true);
          }
        }

        async function deleteMark(id, label) {
          if (!markAccount) return;
          if (!confirm('删除标记「' + (label || '无标签') + '」？')) return;
          try {
            const response = await fetch('/tool/accounts/mark-delete', {
              method: 'POST',
              body: new URLSearchParams({ account: markAccount, mark: String(id) }),
            });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.error || ('HTTP ' + response.status));
            toast('已删除标记');
            await refreshMarks();
          } catch (error) {
            toast('删除失败：' + error.message, true);
          }
        }

        $('mark-close').addEventListener('click', () => $('mark-dialog').close());
        $('mark-create').addEventListener('click', createMark);
        $('mark-list').addEventListener('click', (event) => {
          const button = event.target.closest('button[data-mark-act]');
          if (!button) return;
          const id = Number(button.dataset.mark);
          const label = button.dataset.label || '';
          if (button.dataset.markAct === 'restore') {
            restoreMark(id, label);
          } else {
            deleteMark(id, label);
          }
        });

        $('copy-all').addEventListener('click', async () => {
          const names = state.accounts.filter(matches).map((account) => account.account);
          if (names.length === 0) {
            toast('没有可复制的账号', true);
            return;
          }
          const ok = await copyText(names.join('\n'));
          toast(ok ? '已复制 ' + names.length + ' 个账号名' : '复制失败，请手动选中', !ok);
        });

        $('search').addEventListener('input', (event) => {
          state.query = event.target.value.trim().toLowerCase();
          render();
        });
        $('filter').addEventListener('change', (event) => {
          state.filter = event.target.value;
          render();
        });
        $('refresh').addEventListener('click', () => load(false));

        async function load(silent) {
          try {
            const response = await fetch('/tool/accounts.json', { cache: 'no-store' });
            if (!response.ok) throw new Error('HTTP ' + response.status);
            const data = await response.json();
            state.accounts = data.accounts || [];
            state.databaseEnabled = Boolean(data.databaseEnabled);
            state.databasePath = data.databasePath || null;
            state.loadedAt = new Date();
            render();
          } catch (error) {
            $('stamp').textContent = '读取失败';
            if (!silent) toast('读取账号列表失败：' + error.message, true);
          }
        }

        load(false);
        setInterval(() => {
          if (document.visibilityState === 'visible') load(true);
        }, 10000);
        </script>
        </body>
        </html>
        """;
}
