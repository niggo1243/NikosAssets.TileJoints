using UnityEngine;

namespace NikosAssets.TileJoints
{
    public static class JointHelper
    {
        public static void CopyJointSettings(Joint targetJ, Joint sourceJ)
        {
            if (sourceJ == null || targetJ == null) return;

            // Copy settings from the source hinge joint
            targetJ.enableCollision = sourceJ.enableCollision;
            targetJ.enablePreprocessing = sourceJ.enablePreprocessing;
            
            targetJ.breakForce = sourceJ.breakForce;
            targetJ.breakTorque = sourceJ.breakTorque;
            
            targetJ.autoConfigureConnectedAnchor = sourceJ.autoConfigureConnectedAnchor;
            targetJ.axis = sourceJ.axis;
            targetJ.anchor = sourceJ.anchor;
            targetJ.connectedAnchor = sourceJ.connectedAnchor;
            
            targetJ.connectedArticulationBody = sourceJ.connectedArticulationBody;
            targetJ.massScale = sourceJ.massScale;
            targetJ.connectedMassScale = sourceJ.connectedMassScale;
            
            targetJ.connectedBody = sourceJ.connectedBody;
        }
        
        public static void CopyHingeJointSettings(HingeJoint targetHJ, HingeJoint sourceHJ)
        {
            if (sourceHJ == null || targetHJ == null) return;

            targetHJ.spring = sourceHJ.spring;
            targetHJ.useSpring = sourceHJ.useSpring;

            targetHJ.limits = sourceHJ.limits;
            targetHJ.useLimits = sourceHJ.useLimits;
            targetHJ.useMotor = sourceHJ.useMotor;
            targetHJ.motor = sourceHJ.motor;
            
            CopyJointSettings(targetHJ, sourceHJ);
        }
        
        public static void CopySpringJointSettings(SpringJoint targetSJ, SpringJoint sourceSJ)
        {
            if (sourceSJ == null || targetSJ == null) return;

            // Copy SpringJoint-specific properties
            targetSJ.spring = sourceSJ.spring;
            targetSJ.damper = sourceSJ.damper;
            targetSJ.minDistance = sourceSJ.minDistance;
            targetSJ.maxDistance = sourceSJ.maxDistance;
            targetSJ.tolerance = sourceSJ.tolerance;
            
            CopyJointSettings(targetSJ, sourceSJ);
        }
        
        public static void CopyCharacterJointSettings(CharacterJoint targetCJ, CharacterJoint sourceCJ)
        {
            if (sourceCJ == null || targetCJ == null) return;

            // Copy CharacterJoint-specific properties
            targetCJ.swingAxis = sourceCJ.swingAxis;

            targetCJ.twistLimitSpring = sourceCJ.twistLimitSpring;
            targetCJ.swingLimitSpring = sourceCJ.swingLimitSpring;

            targetCJ.lowTwistLimit = sourceCJ.lowTwistLimit;
            targetCJ.highTwistLimit = sourceCJ.highTwistLimit;
            targetCJ.swing1Limit = sourceCJ.swing1Limit;
            targetCJ.swing2Limit = sourceCJ.swing2Limit;

            targetCJ.enableProjection = sourceCJ.enableProjection;
            targetCJ.projectionDistance = sourceCJ.projectionDistance;
            targetCJ.projectionAngle = sourceCJ.projectionAngle;
            
            CopyJointSettings(targetCJ, sourceCJ);
        }
        
        public static void CopyConfigurableJointSettings(ConfigurableJoint targetCJ, ConfigurableJoint sourceCJ)
        {
            if (sourceCJ == null || targetCJ == null) return;

            // Copy ConfigurableJoint-specific properties
            targetCJ.secondaryAxis = sourceCJ.secondaryAxis;
            targetCJ.xMotion = sourceCJ.xMotion;
            targetCJ.yMotion = sourceCJ.yMotion;
            targetCJ.zMotion = sourceCJ.zMotion;
            targetCJ.angularXMotion = sourceCJ.angularXMotion;
            targetCJ.angularYMotion = sourceCJ.angularYMotion;
            targetCJ.angularZMotion = sourceCJ.angularZMotion;

            targetCJ.linearLimit = sourceCJ.linearLimit;
            targetCJ.lowAngularXLimit = sourceCJ.lowAngularXLimit;
            targetCJ.highAngularXLimit = sourceCJ.highAngularXLimit;
            targetCJ.angularYLimit = sourceCJ.angularYLimit;
            targetCJ.angularZLimit = sourceCJ.angularZLimit;

            targetCJ.targetPosition = sourceCJ.targetPosition;
            targetCJ.targetVelocity = sourceCJ.targetVelocity;
            targetCJ.targetRotation = sourceCJ.targetRotation;
            targetCJ.targetAngularVelocity = sourceCJ.targetAngularVelocity;

            targetCJ.xDrive = sourceCJ.xDrive;
            targetCJ.yDrive = sourceCJ.yDrive;
            targetCJ.zDrive = sourceCJ.zDrive;
            targetCJ.angularXDrive = sourceCJ.angularXDrive;
            targetCJ.angularYZDrive = sourceCJ.angularYZDrive;

            targetCJ.rotationDriveMode = sourceCJ.rotationDriveMode;

            targetCJ.projectionMode = sourceCJ.projectionMode;
            targetCJ.projectionDistance = sourceCJ.projectionDistance;
            targetCJ.projectionAngle = sourceCJ.projectionAngle;

            targetCJ.configuredInWorldSpace = sourceCJ.configuredInWorldSpace;
            targetCJ.swapBodies = sourceCJ.swapBodies;
            
            CopyJointSettings(targetCJ, sourceCJ);
        }
    }
}
