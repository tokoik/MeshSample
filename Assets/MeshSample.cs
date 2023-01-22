using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshSample : MonoBehaviour
{
    const int slices = 32;
    const int stacks = 16;
    const float radius = 3f;

    // Start is called before the first frame update
    void Start()
    {
        // 頂点の数
        int nVertices = (stacks + 1) * (slices + 1);

        // メッシュの頂点の位置の配列
        Vector3[] myVertices = new Vector3[nVertices];

        // メッシュの頂点の法線の配列
        Vector3[] myNormals = new Vector3[nVertices];

        // 各頂点の位置と法線を求める
        for (int j = 0; j <= stacks; ++j)
        {
            // 縦方向のパラメータ
            float v = (float)j / (float)stacks;

            // 各段の緯度 (南極が 0)
            float latitude = Mathf.PI * v;

            // 各段の下側の頂点の高さ
            float y = -radius * Mathf.Cos(latitude);

            // 各段の下段の半径
            float r = radius * Mathf.Sin(latitude);

            // 各段の左端の下側の頂点の頂点番号
            int p0 = j * (slices + 1);

            for (int i = 0; i <= slices; ++i)
            {
                // 横方向のパラメータ
                float u = (float)i / (float)slices;

                // 経度
                float longitude = 2f * Mathf.PI * u;

                // 左から i 番目の四角形の左下の頂点の x 座標値
                float x = r * Mathf.Cos(longitude);

                // 左から i 番目の四角形の左下の頂点の z 座標値
                float z = r * Mathf.Sin(longitude);

                // 左から i 番目の四角形の左下の頂点の頂点番号
                int pi = p0 + i;

                // 左から i 番目の四角形の左下の頂点の位置と法線
                myVertices[pi] = new Vector3(x, y, z);
                myNormals[pi] = myVertices[pi].normalized;
            }
        }

        // 三角形の頂点の数
        int nTriangles = stacks * slices * 6;

        // 三角形のデータ
        int[] myTriangles = new int[nTriangles];

            // 三角形の頂点番号を求める
        for (int j = 0; j < stacks; ++j)
        {
            // 各段の左端の下側の頂点番号の格納先
            int f0 = j * slices * 6;

            // 各段の左端の下側の頂点の頂点番号
            int p0 = j * (slices + 1);

            for (int i = 0; i < slices; ++i)
            {
                // 左から i 番目の四角形の左下の頂点番号の格納先
                int fi = f0 + i * 6;

                // 左から i 番目の四角形の左下の頂点番号
                int pi = p0 + i;

                // 一つ目の三角形の頂点番号
                myTriangles[fi + 0] = pi;
                myTriangles[fi + 1] = pi + slices + 1;
                myTriangles[fi + 2] = pi + 1;

                // 二つ目の三角形の頂点番号
                myTriangles[fi + 3] = pi + slices + 2;
                myTriangles[fi + 4] = pi + 1;
                myTriangles[fi + 5] = pi + slices + 1;
            }
        }

        // メッシュのオブジェクトを作る
        Mesh myMesh = new Mesh();

        // Mesh のオブジェクトに頂点の位置を設定する
        myMesh.SetVertices(myVertices);

        // Mesh のオブジェクトに頂点の法線を設定する 
        myMesh.SetNormals(myNormals);

        // Mesh のオブジェクトに頂点インデックスを設定する
        myMesh.SetTriangles(myTriangles, 0);

        // GameObject から MeshFilter の Component を取り出す
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        // MeshFilter に Mesh のオブジェクトを設定する
        meshFilter.mesh = myMesh;
   }

    // Update is called once per frame
    void Update()
    {
        
    }
}
