using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField]
    private GameObject obj_;
    // ゲーム空間上での位置と向きを表す行列
    public Matrix4x4 worldMatrix { get; set; } = new Matrix4x4();
    void Start()
    {
        // 単位行列に初期化する
        worldMatrix = Matrix4x4.identity;
    }

    // Update is called once per frame
    void Update()
    {
        // 平行移動
        Vector3 vec = new Vector3();
        if (Input.GetKey(KeyCode.W))
        {
            vec.z = 0.5f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            vec.z = -0.5f;
        }
        // 回転
        float rad = 0.0f;
        float lad = 0.0f;
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rad = -2.0f;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rad = 2.0f;
        }
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            lad = -2.0f;
        }
        if(Input.GetKey(KeyCode.RightArrow))
        {
            lad = 2.0f;
        }
            // 回転行列
        Matrix4x4 rotMatrix = Matrix4x4.Rotate(Quaternion.Euler(rad, 0, 0));


        // 平行移動行列
        Matrix4x4 transMatrix = Matrix4x4.Translate(vec);

        // ゲーム空間上の行列に、現在のフレームの変化を表す行列を掛け合わせて更新する
        worldMatrix = worldMatrix * (transMatrix * rotMatrix);

        // ゲーム空間上の行列から座標、回転、拡大縮小を取得して設定する
        transform.position = worldMatrix.GetColumn(3);
        transform.rotation = worldMatrix.rotation;
        transform.localScale = worldMatrix.lossyScale;


        // オブジェクトをプレイヤーに追従させる
        if (obj_ != null)
        {
            Vector4 offset = new Vector4(-2, 0, 0, 0);
            // 位置関係も考慮する為、同次座標系にする
            offset.w = 1;

            // プレイヤーから見て Z ＋方向に 2 離れた位置にオブジェクトを配置する
            var playerToObject = worldMatrix * offset;
            obj_.transform.position = playerToObject;
            if (Input.GetKeyUp(KeyCode.Z))
            {
            }
        }
    }
}
