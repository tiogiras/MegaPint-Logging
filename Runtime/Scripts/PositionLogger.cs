using UnityEngine;

public class PositionLogger : MonoBehaviour
{
    private const string _LogIdentifier = "Position";

    [Header("Data Settings")]
    [SerializeField] private string _objectIdentifier;

    [Header("Logic Settings")]
    [SerializeField] private bool _onlyLogOnChange;
    [SerializeField, Min(0.001f)] private float _logIntervalInSeconds = 0.1f;

    private float _timer;
    private Transform _transform;
    private Vector3 _lastPosition;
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

        Vector3 pos = _transform.position;
        
        if (_onlyLogOnChange && _lastPosition == pos && _hasInitialLog)
            return;
        
        _lastPosition = pos;
        _hasInitialLog = true;
        _timer %= _logIntervalInSeconds;

        Logging.Log(new LogData(DataType.Measurement, _LogIdentifier, _objectIdentifier, $"{{x:{pos.x}, y:{pos.y}, z:{pos.z}}}", gameObject));
    }
}
