using UnityEngine;
using Client.Audio;
using Client.Cats;
using Client.Effect;

public class CatProjectile : MonoBehaviour
{
    [Header("Cat Settings")]
    [SerializeField] private CatType catType = CatType.Normal;   
    
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    private Vector3 _target;
    private bool _moving = false;
    private Transform _transform; 
    private const float ARRIVAL_THRESHOLD_SQR = 0.0025f; 
    private Vector3 _velocity;
    private float _time;
    private bool _useParabola = false;

    public CatType CatType => catType;

    void Awake()
    {
        _transform = transform; 
    }

    public void SetTarget(Vector3 targetPosition)
    {
        _target = targetPosition;
        _moving = true;
    }

    public void Launch(Vector3 initialVelocity)
    {
        _velocity = initialVelocity;
        _moving = true;
        _time = 0f;
        _useParabola = true;
    }

    void Update()
    {
        if (!_moving) return;

        if (_useParabola)
        {
            _time += Time.deltaTime;
            Vector3 gravity = Physics.gravity;
            _transform.position += _velocity * Time.deltaTime + 0.5f * gravity * Time.deltaTime * Time.deltaTime;
            _velocity += gravity * Time.deltaTime;

            if (_transform.position.y <= 0.1f)
            {
                _moving = false;
                Destroy(gameObject);
            }
            return;
        }

        Vector3 currentPosition = _transform.position;
        _transform.position = Vector3.MoveTowards(currentPosition, _target, speed * Time.deltaTime);

        if (Vector3.SqrMagnitude(_transform.position - _target) < ARRIVAL_THRESHOLD_SQR)
        {
            _moving = false;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(catType == CatType.Explosive){
            AudioConstants.SetSfxVolume(0.5f);
            AudioConstants.PlaySound("sfx_cat_explosion");
            EffectSpawner.Instance.PlayEffect(transform, EffectType.Explosion);
        }
        else if(catType == CatType.Normal){
            AudioConstants.SetSfxVolume(0.5f);
            AudioConstants.PlaySound("sfx_cat_impact");
            EffectSpawner.Instance.PlayEffect(transform, EffectType.Impact);
        }
    }
}
