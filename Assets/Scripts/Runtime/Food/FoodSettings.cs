using System;
using UnityEngine;

namespace Etru.Food
{
    [CreateAssetMenu(menuName = "E.T.R.U/Food/Food Settings", fileName = "FoodSettings")]
    public sealed class FoodSettings : ScriptableObject
    {
        [Tooltip("In the order of the boards on the stand. For the hackathon there is only the bean burrito.")]
        [SerializeField] private Dish[] dishes = Array.Empty<Dish>();

        [Tooltip("From this gas (0-1) he cannot eat another bite.")]
        [SerializeField, Range(0f, 1f)] private float fullGas = 0.97f;

        [Tooltip("When his money is short, the vendor writes the dish down and gives it to him anyway.")]
        [SerializeField] private bool givesOnTab = true;

        [Tooltip("Seconds a short message, such as 'he can't eat any more', stays on the screen.")]
        [SerializeField, Min(0f)] private float messageSeconds = 2.2f;

        [Tooltip("Dinars in his pocket when the stand is played on its own, without a job before it.")]
        [SerializeField, Min(0)] private int testDinars = 600;

        public Dish[] Dishes => dishes;
        public float FullGas => fullGas;
        public bool GivesOnTab => givesOnTab;
        public float MessageSeconds => messageSeconds;
        public int TestDinars => testDinars;
    }
}
