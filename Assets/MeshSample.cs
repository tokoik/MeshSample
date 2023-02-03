using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshSample : MonoBehaviour
{
    const int slices = 100;
    const int stacks = 30;
    const float x0 = -5f;
    const float y0 = -1f;
    const float width = 10f;
    const float height = 6f;

    Vector3[] myVertices;
    Vector3[] myNormals;
    Vector2[] myUVs;

    // Start is called before the first frame update
    void Start()
    {
        // 頂点の数
        int nVertices = (stacks + 1) * (slices + 1);

        // メッシュの頂点の位置の配列
        myVertices = new Vector3[nVertices];

        // メッシュの頂点の法線の配列
        myNormals = new Vector3[nVertices];

        // メッシュのテクスチャ座標
        myUVs = new Vector2[nVertices];

        // 各頂点の位置と法線を求める
        for (int j = 0; j <= stacks; ++j)
        {
            // 縦方向のパラメータ (0→1)
            float v = (float)j / stacks;

            // 各段の下側の頂点の高さ
            float yj = y0 + height * v;

            // 各段の左端の下側の頂点の頂点番号
            int p0 = j * (slices + 1);

            for (int i = 0; i <= slices; ++i)
            {
                // 横方向のパラメータ (0→1)
                float u = (float)i / slices;

                // 左から i 番目の四角形の左下の頂点の x 座標値
                float xi = x0 + width * u;

                // 左から i 番目の四角形の左下の頂点の頂点番号
                int pi = p0 + i;

                // 左から i 番目の四角形の左下の頂点の位置と法線
                myVertices[pi].Set(xi, yj, 0);
                myNormals[pi] = Vector3.back;

                // 左から i 番目の四角形の左下の頂点のテクスチャ座標
                myUVs[pi].Set(u, v);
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

        // Mesh のオブジェクトに頂点のテクスチャ座標を設定する 
        myMesh.SetUVs(0, myUVs);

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
        // 経過時間を取り出す
        float t = Time.time;

        // 経過時間にもとづいて変形速度を決定する
        float s = t * 20f;

        // 変更後の頂点位置の格納先
        Vector3[] vertices = new Vector3[myVertices.Length];

        // 変更後のテクスチャ座標の格納先
        Vector2[] uvs = new Vector2[myVertices.Length];

        // 回転の中心
        Vector2 c = new Vector2(0.5f, 0.5f);

        // すべての頂点について
        for (int i = 0; i < myVertices.Length; ++i)
        {
            // 経過時間にもとづいて変形率を決定する
            //float r = Mathf.Sin(s);
            //float r = Mathf.Sin(s + myVertices[i].x);
            //float r = Mathf.Sin(s + myVertices[i].magnitude);
            float r = Mathf.Sin(s + myVertices[i].magnitude * 2f);

            // 元の図形の各頂点の位置を法線方向に移動する
            vertices[i] = myVertices[i] + myNormals[i] * r;

            // テクスチャ座標を取り出して回転の中心の位置を原点にする
            Vector2 uv = myUVs[i] - c;

            // テクスチャ座標を回転する
            uvs[i] = Quaternion.Euler(0, 0, t * Mathf.Rad2Deg) * uv;

            // 回転の中心の位置を元に戻す
            uvs[i] += c;
        }

        // MeshFilter から Mesh のオブジェクトを取り出す
        Mesh myMesh = GetComponent<MeshFilter>().mesh;

        // Mesh の頂点のデータを挿げ替える
        myMesh.SetVertices(vertices);

        // Mesh のテクスチャ座標を挿げ替える
        myMesh.SetUVs(0, uvs);

        // 法線ベクトルを再計算する
        myMesh.RecalculateNormals();
    }
}
