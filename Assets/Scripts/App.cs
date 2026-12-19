using UnityEngine;

public class App : MonoBehaviour
{
    void Awake()
    {
        // リフレッシュレートに依存しない様に固定する
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}
