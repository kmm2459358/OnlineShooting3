// 「フロクのいなりずし」の全体シーケンス、フレーム制御
//
// ■プログラムの説明
// 通信の接続、切断、送受信の定型処理をまとめたクラスです.
// 接続全般の処理を OnGUI()、UpdateReady() 関数で行います.
// ゲームは UpdateGame() 関数でを行っています. 
// ゲーム本体のプログラムは GameControllerクラス で処理していますがゲーム内の通信制御は このクラスで処理しています.
// ゲームで使用するデータの送受信は LateUpdate() 関数内の NetworkController.UpdateSync() 関数で処理しています.
// 切断を検知したら NotifyDisconnection() 関数が呼び出されます.
//
/// 役割
/// ・タイトル画面
/// ・ネットワーク接続
/// ・ゲーム開始
/// ・ゲーム進行
/// ・リザルト表示
/// ・切断監視
///
/// また、NetworkControllerを利用して
/// フレーム同期を制御する。
/// 
/// FixedUpdate()
/// ↓
/// ゲーム1フレーム進行
/// ↓
/// Time.timeScale = 0
///


// 通信回りの親であり　ゲーム進行の親

using System.Net;
using TMPro;
using UnityEngine;
using static GameEnum;

public class GameControl : MonoBehaviour {

    private FPSCounter fpsCounter = new FPSCounter();
    public TMP_InputField iPInput;

    // 現在のゲーム状態
    GameMode m_gameMode;
    // デフォルトのタイムスケールを記憶しておく.
    float m_timeScale;

    // 接続先IPアドレス
    string m_hostAddress;
    // ネットワーク同期管理
    NetworkController m_networkController = null;

    public TMP_Dropdown m_playMode;

    public TMP_InputField m_buffuCount;

    //ゲーム内情報を可視化するためのテキストボックス
    public TMP_Text m_debugShowText;

    // メンバ変数の追加
    FPSCounter fPSCounter;

    public enum GameMode {
		Ready = 0,  //接続待ち.        
        Game,       //ゲーム中.
        Result,     //結果表示.
	};


	void Awake()
	{
        // デフォルト速度を保存
        m_timeScale = 1;

        // ネットワーク同期完了までは停止
        Time.timeScale = 0;
    }


	// Use this for initialization
	void Start()
	{
        // 接続待ち状態から開始
        m_gameMode = GameMode.Ready;

        // ホスト名を取得します.
		m_hostAddress = GetServerIPAddress();
        // クライアントを選択した時の接続するサーバのアドレスを入力します.
        iPInput.text = m_hostAddress ;

        // fPSCounterメンバ変数の初期化(FPSCounterのインスタンス)
        fPSCounter = new FPSCounter();
    }
	
	void FixedUpdate() {

        switch (m_gameMode) {
		case GameMode.Ready:
			UpdateReady();
			break;

		}


        /*
			通常のUnityゲームなら

			FixedUpdate
			↓
			物理更新
			↓
			次フレーム

			ですが、このゲームでは

			同期確認
			↓
			同期済みなら1フレーム進める
			↓
			すぐ停止
			↓
			同期確認 ・・・Loop

			という制御になっています。
		 
		 */
        // フレーム同期を進行してよいかチェックします.
        if (m_networkController != null && m_networkController.IsSync()) {
            // ネットワーク入力が揃っていたら同期済みフラグを消す。
            m_networkController.ClearSync();
            
            Time.timeScale = 0; //この周のFixedUpdate関連の更新はfixedDeltaTimｅで更新されるが、2回目以降の呼び出しを防ぐため=0としています.
		}
	}

    // UI
    public void NetWorkRun1()
    {
        if( m_networkController == null )
        {
            // << 1P >> として起動します.
            m_hostAddress = iPInput.text;

            m_networkController = new NetworkController( m_hostAddress , true , ( MultiPlayMode )m_playMode.value , int.Parse( m_buffuCount.text ));
            PlayerInfo info = PlayerInfo.GetInstance();
            info.SetPlayerId( 0 );  // プレイヤーIDを設定します.

            Debug.Log( m_hostAddress + "で立ち上げ中");

            GameObject.Find( "Title" ).SetActive( false ); // タイトル表示OFF.
        }
    }

    public void NetWorkRun2()
    {
        if( m_networkController == null )
        {
            m_hostAddress = iPInput.text;

            // << 2P >> として起動します.
            m_networkController = new NetworkController( m_hostAddress , false , (MultiPlayMode)m_playMode.value , int.Parse( m_buffuCount.text ));
            PlayerInfo info = PlayerInfo.GetInstance();
            info.SetPlayerId( 1 );  // プレイヤーIDを設定します.

            Debug.Log( m_hostAddress + "で立ち上げ中" );

            GameObject.Find( "Title" ).SetActive( false ); // タイトル表示OFF.
        }
    }

    // ここで通信処理を行います。
    void LateUpdate(){

        if (m_networkController != null) {

            // UpdateSync() で 入力取得 → 送信 → 受信 → 同期判定 をやっています
            if (m_networkController.UpdateSync()) {
                // 停止状態を解除します
                Resume(); // Time.timeScale = 1; になり FixedUpdate が可能になります
            }
            else {
                // 入力情報を受信していないため次のフレームを処理することができません.
                Suspend(); // Time.timeScale = 0; のままゲームは停止
            }
		}



        // 切断検知 (ゲーム中に相手が落ちた場合)
        if( m_networkController != null &&
            m_networkController.IsConnected() == false &&
            m_networkController.IsSuspned() == false &&
            m_networkController.GetSyncState() != NetworkController.SyncState.NotStarted )
        {
            // 切断画面表示 (切断しました)
            NotifyDisconnection();
        }

        // ゲーム内情報を画面に出す
        if (m_networkController != null)
        {
            m_debugShowText.text = "FSP : " + fPSCounter.GetFPS(Time.unscaledDeltaTime) + "\n"
                + m_networkController.GetDebugInfo(Time.unscaledDeltaTime) + "\n"
                + "Time.timeScale = " + Time.timeScale.ToString();
        }

    }


	// 接続待ち.
	void UpdateReady(){

        //通信接続待ちをしてからゲームを始めます.
        if (m_networkController != null) {

            // ゲーム開始
            if (m_networkController.IsConnected() == true) {

                NetworkController.HostType hostType = m_networkController.GetHostType();

                // GameStart() を呼びます
               // GameStart(hostType == NetworkController.HostType.Server);

                // 状態遷移
                m_gameMode = GameMode.Game;
            }
        }
	}

    void NotifyDisconnection()
    {
        // ここに通信切断時のUIを作る
    }



    // 結果表示.

    // ゲーム再開
    public void Resume(){
        Time.timeScale = m_timeScale;
	}

    // ゲーム停止
    public void Suspend(){
		Time.timeScale = 0;
	}


#if false
    void OnGUI() {

        // ボタンが押されたら通信をスタートします.
        if (m_networkController == null) {
            PlayerInfo info = PlayerInfo.GetInstance();

			int x = 50;
			int y = 650;

			// クライアントを選択した時の接続するサーバのアドレスを入力します.
			GUIStyle style = new GUIStyle();
			style.fontSize = 18;
			style.fontStyle = FontStyle.Bold;
			style.normal.textColor = Color.black;
			GUI.Label(new Rect(x, y-25, 200.0f, 50.0f), "対戦相手のIPアドレス", style);
			m_hostAddress = GUI.TextField(new Rect(x, y, 200, 20), m_hostAddress);
			y += 25;

			if (GUI.Button(new Rect(x, y, 150, 20), "対戦相手を待ちます")) {
				// << サーバー >> として起動します.
				m_networkController = new NetworkController(m_hostAddress, true);
                info.SetPlayerId( 0 );  // プレイヤーIDを設定します.

                GameObject.Find("Title").SetActive(false); // タイトル表示OFF.
            }

			if (GUI.Button(new Rect(x+160, y, 150, 20), "対戦相手と接続します")) {
				// << クライアント >> として起動します.
				m_networkController = new NetworkController(m_hostAddress, false);
                info.SetPlayerId( 1 );  // プレイヤーIDを設定します.

                GameObject.Find("Title").SetActive(false); // タイトル表示OFF.
            }
        }

        // リザルト終了時はボタンで << リセット >> できるようにします.
        GameObject resultController = GameObject.Find(m_resultControllerPrefab.name);
        if (resultController && resultController.GetComponent<ResultController>().IsEnd()) {
            // 終了ボタンを表示します.
            if (GUI.Button(new Rect(20, Screen.height - 100, 80, 80), "RESET")) {
                SceneManager.LoadScene("PingPong");
				m_networkController.Disconnect();
				m_networkController = null;
            } 
			return;
        }

        // 切断検知 (ゲーム中に相手が落ちた場合)
        if (m_networkController != null &&
			m_networkController.IsConnected() == false &&
		    m_networkController.IsSuspned() == false &&
		    m_networkController.GetSyncState() != NetworkController.SyncState.NotStarted) {
            // 切断画面表示 (切断しました)
            NotifyDisconnection(); 
		}
    }
#endif



	// 端末のIPアドレスを取得 (最初の章の SampleScene でもあったので、Library化してもいいかも)
	public string GetServerIPAddress() {

		string hostAddress = "";

        // ホスト名取得
        string hostname = Dns.GetHostName();

		// ホスト名からIPアドレスを取得します.
		IPAddress[] adrList = Dns.GetHostAddresses(hostname);

        // IPアドレスメイキング
		for (int i = 0; i < adrList.Length; ++i) {
			string addr = adrList[i].ToString();
			string [] c = addr.Split('.');

            // IPv4選択
            if (c.Length == 4) {
				hostAddress = addr;
				break;
			}
		}

		return hostAddress;
	}
}

public class FPSCounter
{
    //入力同期FPS計測
    float fpsTimer = 0f;
    float fps = 0f;
    int fpsFrameCount = 0;

    public string GetFPS(float deltaTime)
    {
        fpsFrameCount++;

        fpsTimer += deltaTime;
        if (fpsTimer > 0.5f)
        {
            fps = fpsFrameCount / fpsTimer;

            fpsFrameCount = 0;
            fpsTimer = 0f;
        }
        return fps.ToString("F1") + "\n";
    }

}
