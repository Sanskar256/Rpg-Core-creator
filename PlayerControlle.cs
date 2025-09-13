using UnityEngine;
using RPG.Movement;
using RPG.Combats;
using UnityEngine.Rendering;

namespace RPG.Controle
{
    public class PlayerControlle : MonoBehaviour
    {
        Mover move;
        CombatTarget target;
        Fighter fight;

        private void Start()
        {
             move = GetComponent<Mover>();
            target = GetComponent<CombatTarget>();
            fight = GetComponent<Fighter>();
            fight = FindAnyObjectByType<Fighter>();
        }
        void Update()
        {

            if (InteractWithCombats()) return;
            if (InteractWithMove()) return;
           
        }

        public bool InteractWithCombats()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());

            foreach (RaycastHit hit in hits)
            {

              CombatTarget target = hit.transform.GetComponent<CombatTarget>();

                if (target == null) continue;
                 
                if (Input.GetMouseButtonDown(0))
                {
                    fight.Attack(target);   
                }
             return true;
            }
            return false;
        }

        private bool InteractWithMove()
        {
                RaycastHit hit;

                bool Rayhit = Physics.Raycast(GetMouseRay(), out hit);

                if (Rayhit)
                {
                    if (Input.GetMouseButton(0)) 
                    {
                        move.MoveTo(hit.point);
                   
                    }
                return true; 
                }
            return false;
        }

        private static Ray GetMouseRay()
        {
            return Camera.main.ScreenPointToRay(Input.mousePosition);
        }
    }
}