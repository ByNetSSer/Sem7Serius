using UnityEngine;
using System.Collections;
using BehaviorDesigner.Runtime.Tasks;
[TaskCategory("IA SC/ Node View")]
public class ActionViewEnemy : ActionView
{
        
        public override void OnStart()
        {
            base.OnStart();
        }
        public override TaskStatus OnUpdate()
        {
        /*
            if (AIEye.ViewEnemy!=null)
            {
                return TaskStatus.Success;
            }
        */
            return TaskStatus.Failure;
        }
        

    }
