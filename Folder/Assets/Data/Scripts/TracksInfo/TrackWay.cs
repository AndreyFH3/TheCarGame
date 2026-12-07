 using UnityEngine;

public class TrackWay : MonoBehaviour
{
    [SerializeField] private int numberWay;
    public int NumberWay => numberWay;

    public System.Action<int> OnColliderTouched;

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody && other.attachedRigidbody.TryGetComponent<PrometeoCarController>(out _))
            OnColliderTouched?.Invoke(NumberWay);
    }

    public CollidersCheckers GetSaveData()
    {
        return new CollidersCheckers(transform.position, transform.localScale, transform.eulerAngles, NumberWay);
    }

    public void SetSavedData(CollidersCheckers savable)
    {
        transform.position = savable.Position;
        transform.localScale = savable.Scale;
        transform.eulerAngles = savable.RotationEuler;
        numberWay = savable.WayIndex;
    }

}
