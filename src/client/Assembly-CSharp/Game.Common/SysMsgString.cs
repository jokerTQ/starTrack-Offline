using Defines;

namespace Game.Common
{
	public static class SysMsgString
	{
		public const string PatchArt = "Art resources, please wait...";

		public const string PatchAudio = "Audio resources, please wait...";

		public const string PatchGameData = "Game data resources, please wait...";

		public const string PatchUI = "UI resources, please wait...";

		public static string Init
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "初始化檢查";
				case E_Lang.Jp:
					return "初期化チェック";
				default:
					return "初始化检查";
				}
			}
		}

		public static string DownloadFirstPatchVersion
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "下載更新壓縮檔版號";
				case E_Lang.Jp:
					return "アップデートバージョンファイルダウンロード中";
				default:
					return "下载更新压缩档版号";
				}
			}
		}

		public static string DownloadFirstPatch
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "下載更新壓縮檔";
				case E_Lang.Jp:
					return "アップデート用圧縮ファイルダウンロード中";
				default:
					return "下载更新压缩档";
				}
			}
		}

		public static string Unzip
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "更新檔解壓縮(會花一些時間)...";
				case E_Lang.Jp:
					return "アップデート用圧縮ファイル解凍中…";
				default:
					return "更新档解压缩(会花一些时间)...";
				}
			}
		}

		public static string DeleteZipFiles
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "刪除暫存壓縮檔";
				case E_Lang.Jp:
					return "キャッシュファイルを削除";
				default:
					return "删除暂存压缩档";
				}
			}
		}

		public static string DownloadHolder
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "下載更新清單";
				case E_Lang.Jp:
					return "アップデートリストダウンロード中";
				default:
					return "下载更新清单";
				}
			}
		}

		public static string ShowDownloadSize
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "此次下載資源容量為 {0} MB，\n請按確認後繼續";
				case E_Lang.Jp:
					return "今回のダウンロードファイルサイズは {0} MB、\n確認を押してから続行下さい";
				default:
					return "此次下载资源容量为 {0} MB，\n请按确认后继续";
				}
			}
		}

		public static string ShowHighModelDownloadSize
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "此次高清下載資源為{0}，\n請按確認後繼續";
				case E_Lang.Jp:
					return "ハイクオリティの設定に({0}MB)のデータをダウンロードする必要があります。\nダウンロードしますか？";
				default:
					return "此次高清下载资源为{0}，\n请按确认后继续";
				}
			}
		}

		public static string ShowHighModelDownloadCheck
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "偵測到高清下載資源{0}MB，\n請選擇是否要下載資源";
				case E_Lang.Jp:
					return "引き続きハイクオリティに設定する場合は{0}MBのデータをダウンロードする必要があります。\nダウンロードしますか？";
				default:
					return "侦测到高清下载资源{0}MB，\n请选择是否要下载资源";
				}
			}
		}

		public static string CheckDownloadList
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "檢查更新清單";
				case E_Lang.Jp:
					return "アップデートリストチェック中";
				default:
					return "检查更新清单";
				}
			}
		}

		public static string DownloadPatch
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "下載更新資源";
				case E_Lang.Jp:
					return "アップデートファイルダウンロード中";
				default:
					return "下载更新资源";
				}
			}
		}

		public static string Finish
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "更新完成";
				case E_Lang.Jp:
					return "アップデート終了しました。";
				default:
					return "更新完成";
				}
			}
		}

		public static string SpaceNotEnough
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "下載資源需保留空間{0} MB, 目前可用空間{1} MB。請確保可用空間足夠再進行遊戲, 謝謝。";
				case E_Lang.Jp:
					return "ダウンロードするには空き容量{0} MBが必要です。現在使用可能容量は{1} MB。空き容量を確保してからゲームを進行下さい。";
				default:
					return "下载资源需保留空间{0} MB, 目前可用空间{1} MB。请确保可用空间足够再进行游戏, 谢谢。";
				}
			}
		}

		public static string SpaceIsFull
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "可用空間已滿。請確保空間足夠再進行遊戲，謝謝。";
				case E_Lang.Jp:
					return "空き容量がありません。ストレージに空き容量を確保してからゲームを再起動下さい。";
				default:
					return "可用空间已满。请确保空间足够再进行游戏，谢谢。";
				}
			}
		}

		public static string ServerMaintaining
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "伺服器維護中";
				case E_Lang.Jp:
					return "サーバーメンテナンス中";
				default:
					return "服务器维护中";
				}
			}
		}

		public static string ServerOverload
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "目前的伺服器已滿載，建議您選擇其他伺服器";
				case E_Lang.Jp:
					return "サーバーの人数が上限に達しています。別のサーバーを選んでください";
				default:
					return "目前的服务器已满载，建议您选择其他服务器";
				}
			}
		}

		public static string WiFiDownloadNotify
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "偵測到目前使用的是行動網路，為免下載時間過長或數據費用過高，建議切換為Wi-Fi網路下載。";
				case E_Lang.Jp:
					return "現在はモバイルネットワークを使用しています。ダウンロード時間の短縮やパケット代の節約の為、Wi-Fiに切り替える事をお勧めします。";
				default:
					return "侦测到目前使用的是蜂窝网络，为免下载时间过长或数据费用过高，建议切换为Wi-Fi网路下载。";
				}
			}
		}

		public static string NetworkNotReachable
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "連線終止，網路狀態不佳";
				case E_Lang.Jp:
					return "ネットワーク環境不良のため接続中止しました。";
				default:
					return "连线终止，网络状态不佳";
				}
			}
		}

		public static string DownwardIncompatible
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "偵測到新的遊戲版本(ver {0})\n請前往更新\n(目前遊戲版本為：ver {1})";
				case E_Lang.Jp:
					return "新しいゲームバージョン(ver {0})を見つかりました\nアップデートを行って下さい\n(現在のゲームバージョン：ver {1})";
				default:
					return "侦测到新的游戏版本(ver {0})\n请前往更新\n(目前游戏版本为：ver {1})";
				}
			}
		}

		public static string SdkInitFail
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "連線終止，請檢查網路狀態後再重試。";
				case E_Lang.Jp:
					return "接続が中断しました。ネットワーク環境を再確認下さい。";
				default:
					return "连线终止，请检查网路状态后再重试。";
				}
			}
		}

		public static string GetWebServerDataError
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "獲取伺服器列表失敗，請檢查網路狀態後再重試。";
				case E_Lang.Jp:
					return "サーバーリストのダウンロードが失敗しました。ネットワーク環境を再確認下さい。";
				default:
					return "获取服务器列表失败，请检查网路状态后再重试。";
				}
			}
		}

		public static string GetInitResourceFailed
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "初始化遊戲資源失敗，請重啟後再嘗試。";
				case E_Lang.Jp:
					return "システムエラー。ゲームを再起動してください。";
				default:
					return "初始化游戏资源失败，请重启后再尝试。";
				}
			}
		}

		public static string Confirm
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "確定";
				case E_Lang.Jp:
					return "確 認";
				default:
					return "确定";
				}
			}
		}

		public static string Cancel
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "取消";
				case E_Lang.Jp:
					return "キャンセル";
				default:
					return "取消";
				}
			}
		}

		public static string ConfirmDownload
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "仍要下載";
				case E_Lang.Jp:
					return "ダウンロード確認";
				default:
					return "仍要下载";
				}
			}
		}

		public static string CloseGame
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "關閉遊戲";
				case E_Lang.Jp:
					return "ゲーム終了";
				default:
					return "关闭游戏";
				}
			}
		}

		public static string ShowBulletin
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "顯示公告";
				case E_Lang.Jp:
					return "お知らせ表示";
				default:
					return "显示公告";
				}
			}
		}

		public static string AskMicrophonePermissionFistTime
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "錄音權限的授權，\t可在聊天頻道中直接進行語音訊息，交流更加方便。";
				case E_Lang.Jp:
					return "マイク権限へのアクセスはチャット欄で直接ボイスチャットを行えます。";
				default:
					return "录音权限的授权，可在聊天频道中直接进行语音消息，交流更加方便。";
				}
			}
		}

		public static string AskStoragePermissionFistTime
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "帳號登入數據存儲，需要使用您的存儲功能，為了提供您更良好的遊戲體驗，請確認後繼續。";
				case E_Lang.Jp:
					return "アカウントデータを保存するため、ストレージ権限が必要とされます。より良いゲーム体験を提供する為、権限の許可を下さい。";
				default:
					return "账号登入数据存储，需要使用您的存储功能，为了提供您更良好的游戏体验，请确认后继续。";
				}
			}
		}

		public static string AskMicrophonePermissionSecondTime
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "須允許權限，才能使用語音功能聊天交流，請允許錄音權限。";
				case E_Lang.Jp:
					return "アクセス権限を許可してからボイスチャットを利用できます。マイク権限の許可を下さい。";
				default:
					return "须允许权限，才能使用语音功能聊天交流，请允许录音权限。";
				}
			}
		}

		public static string AskStoragePermissionSecondTime
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "須允許儲存權限才能進行遊戲，請允許存取裝置中的相片、媒體、檔案。";
				case E_Lang.Jp:
					return "ゲームの進行がストレージ権限が必要です。ストレージ権限の写真、メディア、ファイルの許可を下さい。";
				default:
					return "须允许存储权限才能进行游戏，请允许存取装置中的相片、媒体、档案。";
				}
			}
		}

		public static string CantUseMicrophone
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "因語音權限未開啟，所以無法使用語音訊息。(下次欲進行語音聊天時會再詢問權限)";
				case E_Lang.Jp:
					return "マイク権限がない為、ボイスチャットが利用できません。（次にボイスチャットを利用する時に権限の再要求を行います）";
				default:
					return "因语音权限未开启，所以无法使用语音消息。(下次欲进行语音聊天时会再询问权限)";
				}
			}
		}

		public static string CantUseStorage
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "因拒絕了存儲權限，\n遊戲將有可能[b][cc0000]無法正常運行[-][/b]。";
				case E_Lang.Jp:
					return "ストレージ権限が拒否された為、\nゲームは[b][cc0000]正常に運行できない可能性があります。";
				default:
					return "因拒绝了存储权限，\n游戏将有可能[b][cc0000]无法正常运行[-][/b]。";
				}
			}
		}

		public static string ConnectTip
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "更新過程請保持網路訊號暢通，建議使用穩定的WI-FI網路";
				case E_Lang.Jp:
					return "データのダウンロードに時間がかかる場合があります\nなるべく通信環境の良い所で行ってください";
				default:
					return "更新过程请保持网络讯号畅通，建议使用稳定的WI-FI网络";
				}
			}
		}

		public static string CharName01
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "納哈特";
				case E_Lang.Jp:
					return "ナハト";
				default:
					return "纳哈特";
				}
			}
		}

		public static string CharName02
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "庫洛艾";
				case E_Lang.Jp:
					return "クロエ";
				default:
					return "克洛伊";
				}
			}
		}

		public static string CharName03
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "羅納德";
				case E_Lang.Jp:
					return "ロナード";
				default:
					return "罗纳德";
				}
			}
		}

		public static string CharName04
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "莉芙";
				case E_Lang.Jp:
					return "リーヴ";
				default:
					return "莉芙";
				}
			}
		}

		public static string CharContent01
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "戰爭受害孤兒，原獵兵團成員，在獵兵團擔任分隊長的時期，由於某次戰略上的判斷失誤，造成夥伴們的死去，讓自己心中留下深深的罪惡感。\n在那之後，像是逃避般的追求「平凡(自身的安全)」與「平和(大家的安全)」。\n之後和庫洛艾一起接受準遊擊士試驗，並擅自被庫洛艾稱為戰友丶夥伴丶知己等，還被庫洛艾拉著到處跑。\n雖然納哈特覺得庫洛艾是個不黯世事的小女孩，但也被庫洛艾的熱血正義感激發出納哈特的父性…";
				case E_Lang.Jp:
					return "出身国籍不明の準遊撃士。出来る限り目立たないように、『平凡』第一に行動することを信条としている。\n\n遊撃士になってからは小さな依頼をコツコツと……と計画していたが、不幸にも真逆の性格をしたクロエとコンビを組まされることに。\n\n武器は導力銃が仕込まれたハルバード(斧槍)。斧槍術・銃撃のほか、導力式の地雷を仕掛けたりと、準遊撃士でありながらかなり戦闘技術に長けている。";
				default:
					return "战争灾害孤儿，原猎兵团成员，在猎兵团担任分队长的时期，由于某次战略上的判断失误，造成伙伴们的死去，让自己心中留下深深的罪恶感。\n在那之后，像是逃避般的追求「平凡(自身的安全)」与「和平(大家的安全)」。\n之后和克洛伊一起接受准游击士试验，并擅自被克洛伊称为战友丶伙伴丶知己等，还被克洛伊拉着到处跑。\n虽然纳哈特觉得克洛伊是个不谙世事的少女，但也被克洛伊的热血正义感激发出纳哈特的父性…";
				}
			}
		}

		public static string CharContent02
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "盧安貿易商人的掌上明珠、過去是個體弱多病的大家閨秀。因患有先天的心臟病、經常到克洛斯貝爾自治州就診，且接受了心臟移殖手術。\n對解決了《利貝爾異變》的英雄們抱有憧憬，所以病癒後不顧雙親的反對從學園退學，決意成為遊擊士。\n使用導力刀作為武器，是因為真的刀劍太重的緣故。所以才用導力來彌補體力的不足。";
				case E_Lang.Jp:
					return "リベール王国ルーアン地方出身の準遊撃士で、ナハトとコンビを組むことになる少女。\n正義感が強く、曲がったことが許せない性格。幼少の頃から親しんでいる騎士道物語の影響か、やや時代がかった言動をすることも。\n《リベールの異変》を解決した英雄たち(遊撃士)に憧れるあまり、ジェニス王立学園を退学し、両親の反対を押し切って自ら遊撃士になることを決意した。";
				default:
					return "卢安贸易商人的掌上明珠、过去是个体弱多病的大家闺秀。因患有先天的心脏病、经常到克洛斯贝尔自治州就诊，曾经接受了心脏移殖手术。\n对解决了《利贝尔异变》的英雄们抱有憧憬，所以病愈后不顾双亲的反对从学园退学，决意成为游击士。\n使用导力刀作为武器，是因为真的刀剑太重的缘故。所以才用导力来弥补体力的不足。";
				}
			}
		}

		public static string CharContent03
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "隸屬克洛斯貝爾警察局捜查一課的上級捜查官，曾在六年前以最年輕年紀參加《D∴G教團》殲滅作戰，目擊了當時的慘況，而在內心深處有著無法抹滅的傷痛。\n除了克洛斯貝爾自治州外，他並未持有搜查許可權，因此他作為各地遊擊士協會的「協力者」，加入搜查的行列。\n由於認為自己擁有經常會遭遇不幸的體質，會特別去在意隨身攜帶的幸運物和御守、收音機或新聞占卜結果等所帶來的效用。";
				case E_Lang.Jp:
					return "クロスベル警察、捜査一課に所属する上級捜査官。\n\n捜査のためなら手段を選ばない性格で時には暴力を振りかざしてしまう事もあるが、基本的には『罪を憎んで人を憎まず』の主義で、面倒見もそれほど悪くはない。\n\n数年前に決行されたある教団の殲滅作戦後、残党勢力を洗い出すためにゼムリア大陸各地に赴き、遊撃士協会の《協力員》という形で単独捜査を続けていたのだが……。";
				default:
					return "隶属克洛斯贝尔警察局搜查一课的上级捜查官，曾在六年前以最年轻年纪参加《教团事件》歼灭作战，目击了当时的惨况，而在内心深处有着无法抹灭的伤痛。\n除了克洛斯贝尔自治州外，他并无持有搜查权限，因此他作为各地游击士协会的「协力者」，加入搜查的行列。\n由于认为自己拥有经常会遭遇不幸的体质，会特别去在意随身携带的幸运物和御守、收音机或新闻占卜结果等所带来的效用。";
				}
			}
		}

		public static string CharContent04
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "《妖精科技》公司的年輕社長，為了繼承父親的都市計畫，在世界各地累積財富。\n與其說是商才不如說是博才，在《利貝爾異變》之前，就把利貝爾股票賣空，來換取財富，即使是克洛斯貝爾的《教團事件》發生後，也能賣空克洛斯貝爾股票獲得巨大利潤。\n使用的武器是導力式手甲，參考了東方的泰斗流並融合了導力魔法，獨自發展成格鬥技來使用。";
				case E_Lang.Jp:
					return "天使のような微笑みと悪魔よりも腹黒い野心を持つベンチャー企業《エルフェンテック》の若き社長。\n\n企業家であると同時に貴族的な考えも持っており、『ミラ(金)は使うもの、貯めるものではない』という信条の持ち主。\n\n商才というより博才があり、《リベールの異変》やクロスベルで起こった《教団事件》の際、各地の混乱に乗じて株取引で大儲けし、莫大な富を築き上げた。";
				default:
					return "《妖精科技》公司的年轻社长，为了继承父亲的都市计划，在世界各地累积财富。\n与其说是商才不如说是博才，在《利贝尔异变》之前，就把利贝尔股票卖空，来换取财富，即使是克洛斯贝尔的《教团事件》发生后，也能卖空克洛斯贝尔股票获得巨大利润。\n使用的武器是导力式手甲，参考了东方的泰斗流并融合了导力魔法，独自发展成格斗技来使用。";
				}
			}
		}

		public static string PlayMovieContent
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "是否播放開頭動畫？\n(部分設備可能無法正常播放)";
				case E_Lang.Jp:
					return "是否播放开头动画？\n(部分设备可能无法正常播放)";
				default:
					return "是否播放开头动画？\n(部分设备可能无法正常播放)";
				}
			}
		}

		public static string PlayMovieOk
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "播放";
				case E_Lang.Jp:
					return "播放";
				default:
					return "播放";
				}
			}
		}

		public static string PlayMovieCancel
		{
			get
			{
				switch (BR.Lang)
				{
				case E_Lang.Zh:
					return "略過";
				case E_Lang.Jp:
					return "略过";
				default:
					return "略过";
				}
			}
		}
	}
}
