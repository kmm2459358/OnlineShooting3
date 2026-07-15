using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class DebugConsole : MonoBehaviour
{
    // 外部DLL（kernel32.dll）の関数を利用するため、DLL内の関数との結び付けを DllImport を使って実現している
    [DllImport("kernel32.dll")]
    // C#側に宣言だけ作り、実体はkernel32.dll側にあるAllocConsole()を呼び出せるようにする
    static extern bool AllocConsole();

    void Awake()
    {
#if UNITY_STANDALONE_WIN
        AllocConsole();

        // 標準出力（コンソールに文字を出す場所）を取得して、書き込み用のStreamWriterを作成します
        var writer = new System.IO.StreamWriter(Console.OpenStandardOutput());

        // 書き込みを毎回すぐ反映する設定。
        // falseの場合、内部バッファに一時保存されてすぐ表示されないことがあります
        writer.AutoFlush = true;

        // C# の Console.WriteLine() の出力先を、先ほど作ったコンソール出力へ変更します
        Console.SetOut(writer);

        // 実際にコンソールへ文字を出力します
        Console.WriteLine("Console Start");

        //これ以降はどこの場所でも Console.WriteLine()をつかえる。
#endif
    }
}