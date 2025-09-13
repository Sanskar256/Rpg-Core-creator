using UnityEngine;
using RPG.Movement;



namespace RPG.Combats
{
    public class Fighter : MonoBehaviour
    {
        [SerializeField] float stopingDistance = 5f;    
        Transform target;
        Mover move;
    
        private void Start()
        {
            move = GetComponent<Mover>();
            if (move == null)
            {
                move = FindAnyObjectByType<Mover>();
            }

        }

        private void Update()
        {
            if (target == null) return;
            
            bool InRange = Vector3.Distance(transform.position , target.position) < stopingDistance;

            if (target != null && !InRange)
            {
                move.MoveTo(target.position);
            }
            else
            {
                move.Stop();
                target = null;
            }
            
        }

        public void Attack(CombatTarget combattarget)
        {
          target = combattarget.transform;
           
        }

     
    }
}