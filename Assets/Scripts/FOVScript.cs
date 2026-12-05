using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FOV : MonoBehaviour
{
    private Mesh mesh;
    [SerializeField] private LayerMask layermask;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private float detectionTime;
    [SerializeField] private float fov = 90f;
    [SerializeField] private float viewDistance = 50;
    [SerializeField] private int rayCount = 50;
    [SerializeField] private Enemy enemyToTest;
    [SerializeField] private Transform player; // : )
    [SerializeField] private SpriteMask SpriteMask;
    private Dictionary <Enemy, float> _enemiesInFov =new();
    private Vector3 origin;
    private float startingAngle;
    private Vector3 _aimDirection;
    public static Vector3 GetVectorFromAngle(float angle) {
        float angleRad = angle * (Mathf.PI/180f);
        return new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }
    public static float GetAngleFromVectorFloat(Vector3 dir){
        dir = dir.normalized;
        float n = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if( n < 0){
            n += 360;
        }
        return n;
    }
   
    void Start()
    {
        mesh=new Mesh();
        GetComponent<MeshFilter>().mesh=mesh;
    }

    void LateUpdate()
    {
        float angle = startingAngle;
        float angleIncrease = fov/rayCount;
        Vector3[] vertices = new Vector3[rayCount+1+1];
        Vector2[] uv= new Vector2[vertices.Length];
        int[] triangles=new int[rayCount * 3];
        vertices[0] = origin;
        int vertexIndex = 1;
        int triangleIndex = 0;
        DetectEnemies();
        for(int i = 0; i <= rayCount; i++) {
            Vector3 vertex;
            RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, GetVectorFromAngle(angle), viewDistance, layermask);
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
        mesh.RecalculateBounds();
    }
    public void SetOrigin(Vector3 origin){
        this.origin = origin;
    }

    public void DetectEnemies()
    {
      Collider2D[] hits = Physics2D.OverlapCircleAll(origin, viewDistance,enemyMask);
      foreach (Collider2D hit in hits)
      {
          Enemy enemy = hit.GetComponent<Enemy>();
          if (SeeEnemy(enemy))
          {
              _enemiesInFov.TryAdd(enemy, 0f);
          }
      }
      List<Enemy> tempList = new List<Enemy>(_enemiesInFov.Keys);
      foreach (Enemy enemy in tempList)
      {
          if (enemy == null || !SeeEnemy(enemy))
          {
              _enemiesInFov.Remove(enemy);
              continue;
          }
          
              _enemiesInFov[enemy]+= Time.deltaTime;

          if (_enemiesInFov[enemy] >= detectionTime)
          {
                enemy.StartChase(player.transform);
                _enemiesInFov.Remove(enemy); //this is dumb
          }
      }
    }
    public bool SeeEnemy(Enemy enemy)
    {
        Vector2 directionToEnemy = enemy.transform.position - origin;
        float distance = directionToEnemy.magnitude;
        if (distance > viewDistance) return false;
        float angle = Vector2.Angle(_aimDirection, directionToEnemy);
        if (angle > fov / 2f) return false;
        
        RaycastHit2D hit = Physics2D.Raycast(origin,directionToEnemy.normalized,distance,layermask);
        if( hit.collider != null) return false;
        
        return true;
    }
    public void SetAimDirection(Vector3 aimDirection){  
        _aimDirection = aimDirection;
        startingAngle = GetAngleFromVectorFloat(aimDirection) + fov / 2f;
    }
}

