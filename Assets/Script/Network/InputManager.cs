using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// マウス入力1フレーム分のデータ
/// ネットワーク送受信用のデータ構造体
/// </summary>
public struct MouseData
{
    // 入力取得時のフレーム番号
    public int frame;

    // 左クリック状態
    public bool mouseButtonLeft;

    // 右クリック状態
    public bool mouseButtonRight;

    // マウス座標
    public float mousePositionX;
    public float mousePositionY;

    // 矢印キー状態
    public bool upButton;
    public bool downButton;
    public bool rightButton;
    public bool leftButton;

    // ショットキー状態
    public bool shootButton;

    // 低速移動状態
    public bool slowButton;

    // ダメージ状態
    public int damageCount;

    // デバッグ表示用
    public override string ToString()
    {
        string str = "";

        str += "frame:" + frame;
        str += " mouseButtonLeft:" + mouseButtonLeft;
        str += " mouseButtonRight:" + mouseButtonRight;
        str += " mousePositionX:" + mousePositionX;
        str += " mousePositionY:" + mousePositionY;

        return str;
    }

};

/// <summary>
/// 入力データ群
/// （複数フレーム分をまとめて送る場合などに利用）
/// </summary>
public struct InputData
{   
	public int 			count;		// データ数.
	public int			flag;		// 各種フラグ.
	public MouseData[] 	datum;		// キー入力情報.
};

/// <summary>
/// 入力管理クラス
/// ローカル入力の取得と同期済み入力の管理を行う
/// </summary>
public class InputManager : MonoBehaviour {

    private static int playerNum = 2;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;

    int x, y;

    // プレイヤーごとの同期済み入力データ
    // [0] サーバ
    // [1] クライアント
    MouseData[] m_syncedInputs = new MouseData[playerNum]; //同期済みの入力値.

    //現在の入力値(これを送信させる).
    MouseData m_localInput;

    private void Start()
    {
        // キー取得
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
    }


    [SerializeField] TextMeshProUGUI m_debugShowText;

    void Update()
    {
        PlayerInfo info = PlayerInfo.GetInstance();
        m_debugShowText.text = info.GetPlayerId().ToString();
    }


    /// <summary>
    /// FixedUpdate
    /// 物理演算更新タイミングで入力を取得
    /// （同期処理向け）
    /// </summary>
    void FixedUpdate() {

        //Debug.Log(gameObject.name + Time.frameCount.ToString() + " scale:" + Time.timeScale.ToString());

        // 現在のマウスボタン状態を取得

        // 左クリック中か
        m_localInput.mouseButtonLeft = jumpAction.IsPressed() || Mouse.current.leftButton.isPressed;

        // 右クリック中か
        m_localInput.mouseButtonRight = Mouse.current.rightButton.wasPressedThisFrame;

        // 移動キー入力
        m_localInput.upButton = Input.GetKey(KeyCode.UpArrow);
        m_localInput.downButton = Input.GetKey(KeyCode.DownArrow);
        m_localInput.rightButton = Input.GetKey(KeyCode.RightArrow);
        m_localInput.leftButton = Input.GetKey(KeyCode.LeftArrow);

        // ショットキー入力
        m_localInput.shootButton = Input.GetKey(KeyCode.Z);

        // 低速キー入力
        m_localInput.slowButton = Input.GetKey(KeyCode.LeftShift);

        // スクリーン座標取得
        //Vector3 pos = Mouse.current.position.ReadValue();
        Vector2 pos = moveAction.ReadValue<Vector2>();

        // ワールド座標を保存
        m_localInput.mousePositionX = pos.x;
        m_localInput.mousePositionY = pos.y;
    }

    public void OnDamage()
    {
        m_localInput.damageCount++;
    }

    /// <summary>
    /// 現在のローカル入力を取得
    /// 主に送信用
    /// </summary>
    public MouseData GetLocalMouseData() {
        return m_localInput;
    }


    /// <summary>
    /// 同期済み入力データ取得
    /// id:
    /// 0 = サーバ
    /// 1 = クライアント
    /// </summary>
    public MouseData GetMouseData(int id) {
        //		Debug.Log("id:" + id + "' " + inputData.Length);
        return m_syncedInputs[id];
    }

    /// <summary>
    /// 同期済み入力データセット用
    /// ネットワーク受信後に呼び出す
    /// </summary>
    public void SetInputData(int id, MouseData data) {
        m_syncedInputs[id] = data;
    }
}

