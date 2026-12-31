
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;
    // 回転角度
    private float pitch = 0.0f;
    private float yaw = 0.0f;
    [SerializeField] private float rote = 2.0f;

    // 位置
    private Vector3 position = Vector3.zero;
    public Matrix4x4 worldMatrix { get; set; } = Matrix4x4.identity;

    //視野角
    [SerializeField] private float viewAngle_ = 30.0f;
    //視野角(ラジアン)
    public float viewRadian { get => viewAngle_ * Mathf.Deg2Rad; }

    private void Start()
    {
        position = new Vector3(0, 5, 0);
    }

    void Update()
    {
        // 回転
        if (Input.GetKey(KeyCode.UpArrow))
            pitch -= rote;

        if (Input.GetKey(KeyCode.DownArrow))
            pitch += rote;

        if (Input.GetKey(KeyCode.LeftArrow))
            yaw -= rote;
            
        if (Input.GetKey(KeyCode.RightArrow))
            yaw += rote;

        // 回転行列
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0.0f);

        // 移動方向
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            move.z += speed;
            
        if (Input.GetKey(KeyCode.S))
            move.z -= speed;

        // オブジェクトの向きに合わせて移動
        position += rotation * move;

        // ワールド行列を生成
        Matrix4x4 rotMatrix = Matrix4x4.Rotate(rotation);
        Matrix4x4 transMatrix = Matrix4x4.Translate(position);

        worldMatrix = transMatrix * rotMatrix;

        // Transformに反映
        transform.position = worldMatrix.GetColumn(3);
        transform.rotation = worldMatrix.rotation;
    }
}
