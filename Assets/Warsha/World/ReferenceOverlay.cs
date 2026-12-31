using UnityEngine;

namespace Warsha.EnvironmentArt
{
    // Bind by asset identity. Never edit the mesh or material owned by the base scene.
    public sealed class ReferenceOverlay : MonoBehaviour
    {
        public Mesh original, openWall;
        public Material canopy, movingLeaves;
        MeshFilter wall;
        MeshCollider collision;
        MeshRenderer leaves;

        void OnEnable()
        {
            foreach (var mesh in FindObjectsByType<MeshFilter>())
            {
                if (mesh.gameObject.scene == gameObject.scene) continue;
                if (mesh.sharedMesh == original && original && openWall)
                {
                    wall = mesh;
                    collision = wall.GetComponent<MeshCollider>();
                    wall.sharedMesh = openWall;
                    if (collision) collision.sharedMesh = openWall;
                }
                if (movingLeaves && canopy && mesh.TryGetComponent<MeshRenderer>(out var r)
                    && r.sharedMaterial == canopy && mesh.transform.parent && mesh.transform.parent.name == "Trees_01")
                {
                    leaves = r;
                    leaves.sharedMaterial = movingLeaves;
                }
            }
        }

        void OnDisable()
        {
            if (wall && wall.sharedMesh == openWall) wall.sharedMesh = original;
            if (collision && collision.sharedMesh == openWall) collision.sharedMesh = original;
            if (leaves && leaves.sharedMaterial == movingLeaves) leaves.sharedMaterial = canopy;
        }
    }
}
