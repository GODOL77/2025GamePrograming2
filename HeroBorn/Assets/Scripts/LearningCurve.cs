using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    public int CurrentAge = 30;
    public int AddedAge = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(30 + 1);
        Debug.Log(CurrentAge + 1);
        ComputeAge();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void ComputeAge()
    {
        Debug.Log(CurrentAge + AddedAge);
    }
}
