using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Core
{


    public class ActionScheduler : MonoBehaviour
    {
        IAction currentAction;

        public string GetCurrentActionString()
        {
            if (currentAction == null) return "Current action is null";
            return currentAction.ToString();
        }

        public IAction GetCurrentAction()
        {
            return currentAction;
        }

        public void StartAction(IAction action)
        {
            if (currentAction == action) return;

            if (currentAction != null)
            {
                currentAction.Cancel();
            }

            currentAction = action;
        }

        public void CancelCurrentAction()
        {
            Debug.Log("CancelCurremtAction " + gameObject.name);
            StartAction(null);
        }

    }
}
