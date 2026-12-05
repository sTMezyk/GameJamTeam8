using UnityEngine;
using System.Collections;
public class FOV : MonoBehaviour
{
    public static Vector3 GetVectorFromAngle(float angle) {
    float angleRad = angle * (Mathf.PI/180f);
    return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }
    void Start()
    {
        Mesh mesh=new Mesh();
        GetComponent<MeshFilter>().mesh=mesh;
        float fov = 90f;
        Vector3 origin = Vector3.zero;
        int rayCount = 50;
        float angle = 0f;
        float angleIncrease = fov/rayCount;
        float viewDistance = 50;
        Vector3[] vertices = new Vector3[rayCount+1+1];
        Vector2[] uv= new Vector2[vertices.Length];
        int[] triangles=new int[rayCount * 3];
        int vertexIndex = 1;
        int triangleIndex = 0;
        for(int i = 0; i <= rayCount; i++) {
            Vector3 vertex;
            RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, GetVectorFromAngle(angle), viewDistance);
            if(raycastHit2D.collider == null){
                vertex = origin + GetVectorFromAngle(angle) * viewDistance;
            }else{
                vertex = raycastHit2D.point;
            }
            vertices[vertexIndex] = vertex;
            if (i >0){
                triangles[triangleIndex + 0] = 0;
                triangles[triangleIndex + 1] = vertexIndex -1;
                triangles[triangleIndex + 2] = vertexIndex;
                triangleIndex += 3;
            }
            vertexIndex++;
            angle -= angleIncrease;  
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
    }

    void Update()
    {
        
    }
}

