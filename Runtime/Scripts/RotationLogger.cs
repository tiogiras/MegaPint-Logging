using UnityEngine;

public class RotationLogger : MonoBehaviour
{
    private const string _LogIdentifier = "Rotation";

    [Header("Data Settings")]
    [SerializeField] private string _objectIdentifier;

    [Header("Logic Settings")]
    [SerializeField] private bool _onlyLogOnChange;
    [SerializeField, Min(0.001f)] private float _logIntervalInSeconds = 0.1f;

    private float _timer;
    private Transform _transform;
    private Vector3 _lastEuler;
    private bool _hasInitialLog;
    
    private void Awake()
    {
        _transform = transform;
    }

    private void Update()
    {
        _timer += Time.unscaledDeltaTime;
        
        if (_timer < _logIntervalInSeconds)
            return;

        Vector3 euler = _transform.rotation.eulerAngles;
        
        if (_onlyLogOnChange && _lastEuler == euler && _hasInitialLog)
            return;
        
        _lastEuler = euler;
        _hasInitialLog = true;
        _timer %= _logIntervalInSeconds;

        Logging.Log(new LogData(DataType.Measurement, _LogIdentifier, _objectIdentifier, $"{{x:{euler.x}, y:{euler.y}, z:{euler.z}}}", gameObject));
    }
}
