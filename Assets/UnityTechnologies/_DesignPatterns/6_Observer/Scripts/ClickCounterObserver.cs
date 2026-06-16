using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.Observer
{
    public class ClickCounterObserver : MonoBehaviour
    {
        [SerializeField] List<ButtonSubject> subjectsToObserve;
        List<int> counts = new();

        private void Start()
        {
            foreach (var subject in subjectsToObserve)
            {
                subject.Clicked += OnButtonClicked;
                counts.Add(0);
            }
        }

        private void OnButtonClicked(ButtonSubject subject)
        {
            foreach (var s in subjectsToObserve)
            {
                if (s == subject)
                {
                    var idx = subjectsToObserve.IndexOf(s);
                    counts[idx]++;
                    Debug.Log($"{subjectsToObserve[idx]} clicked {counts[idx]} times");
                }
            }
        }
    }
}