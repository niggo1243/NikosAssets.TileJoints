using NikosAssets.Helpers.Extensions;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    public class RotateTileGroup
    {
        public float deltaTime;
        public float speed;

        public void RotateAroundPoint(TileGroup tileGroup, Vector3 pivotPoint, Vector3 globalAngleAxis)
        {
            foreach (Rigidbody tileRigidBody in tileGroup.GetTileRigidBodies())
                RotateTileBodyAroundPoint(tileRigidBody, pivotPoint, globalAngleAxis);
        }
        
        public void RotateTileBodyAroundPoint(Rigidbody tileBody, Vector3 pivotPoint, Vector3 globalAngleAxis)
        {
            Quaternion q = Quaternion.AngleAxis(speed * deltaTime, globalAngleAxis);
            tileBody.MovePosition(q * (tileBody.position - pivotPoint) + pivotPoint);
            tileBody.MoveRotation(tileBody.rotation * q);
        }
        
        public void RotateToLookAtPoint(TileGroup tileGroup, Vector3 targetPoint)
        {
            Vector3 com = tileGroup.GetCenterOfMass();
            RotateToLookAtPoint(tileGroup, com, targetPoint);
        }
        
        public void RotateToLookAtPoint(TileGroup tileGroup, Vector3 pivotPoint, Vector3 targetPoint)
        {
            //TODO hack!!!
            targetPoint = targetPoint.GetWithNewY(pivotPoint.y);
            foreach (Rigidbody tileRigidBody in tileGroup.GetTileRigidBodies())
                RotateTileBodyToLookAtPoint(tileRigidBody, pivotPoint, targetPoint);
        }

        public void RotateTileBodyToLookAtPoint(Rigidbody tileBody, Vector3 pivotPoint, Vector3 targetPoint)
        {
            Transform tileTrans = tileBody.transform;
            Vector3 currentForward = tileTrans.forward;

            Vector3 bodyPos = tileBody.position;
            Quaternion bodyRot = tileBody.rotation;
            float deltaSpeed = deltaTime * speed;

            //Debug.DrawRay(pivotPoint, tileTrans.forward, Color.red);

            // Direction from the pivot to the target
            Vector3 directionToTarget = (targetPoint - pivotPoint).normalized;
            // Compute the axis of rotation (cross product)
            Vector3 rotationAxis = Vector3.Cross(currentForward, directionToTarget);
            
            // Compute the angle of rotation (dot product)
            float angle = Vector3.SignedAngle(currentForward, directionToTarget, rotationAxis);
            
            // Create a rotation step using AngleAxis
            Quaternion rotationStep = Quaternion.AngleAxis(angle * deltaSpeed, rotationAxis);
            // Calculate the new position around the pivot point
            Vector3 newPosition = rotationStep * (bodyPos - pivotPoint) + pivotPoint;
            
            // Apply the position and rotation
            tileBody.MovePosition(newPosition);
            tileBody.MoveRotation(bodyRot * rotationStep);
        }
    }
}
