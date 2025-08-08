using UnityEngine;

namespace NikosAssets.TileJoints
{
    public class BuildHingeJointTiles : BaseBuildTileJoints<HingeJoint, TileWithHingeJoints>
    {
        public override void CopyJointSettings(HingeJoint targetJ, HingeJoint sourceJ)
        {
            JointHelper.CopyHingeJointSettings(targetJ, sourceJ);
        }
    }
}
