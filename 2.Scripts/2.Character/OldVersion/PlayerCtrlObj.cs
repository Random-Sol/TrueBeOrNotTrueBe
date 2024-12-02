//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using DefineEnums;


//public class PlayerCtrlObj : CharBase
//{
//    //스탯
//    int _level;
//    int _nowHP;
//    int _nowXp;
//    int _nextXp;
//    int _preXp;
//    int _nowlevel;
//    float _attactDistance = 100;


//    ActionCamaraObj _actCam;
//    UIMiniInfoBox _uiMiniInfoBox;
//    List<Transform> _movementPointList;

//    // 무기관련
//    float _reloadTime = 4f;
//    int _maxBulletCount = 12;
//    float _PassReloadTime;
//    int _nowBulletCount;

//    bool _isReload;

//    float _CameramoveSpeed = 0.5f;
//    float _rotY = 60;

//    public override float _hpRate { get { return (float)_nowHP / _hp; } }
//    public override string _myName { get { return _name; } }
//    public override int _finishedDamage { get { return _att; } }  // 따루둔이유는 나중에 무기나 그런거장착하여 계산식을 리턴에 넣을 수 있기때문
//    public override int _finishedDefence { get { return _def; } }
//    public float _xpRate { get { return (float)_nowXp / (_nextXp - _preXp); } }

//    void Start()
//    {
//        // 임시
//        // 인덱스, 공격력, 방어력, HP, 필요경험치
//        //InitSetData("홍길동", 1);
//        ////_nowXp = 0;
//        ////_nowlevel = 0;
//        //

//        // 임시
//        //string buff = GameTableManager._instance.Get(TableName.ResEffectTable).ToS(1, "ResName");
//        //Debug.Log(buff); //테스트용
//        //
//    }

//    void Update()
//    {
//        if (_isDead || IngameManager._instance._currentState != InGameState.Play)
//        {
//            return;
//        }

//        if (_isReload)
//        {
//            _PassReloadTime += Time.deltaTime;
//            if (_PassReloadTime >= _reloadTime * Time.deltaTime)
//            {
//                _PassReloadTime = 0;
//                _uiMiniInfoBox.SetMagazineRate(++_nowBulletCount);
//                if (_nowBulletCount == _maxBulletCount)
//                {
//                    _isReload = false;
//                }
//            }
//            return;
//        }

//        if (Input.GetButtonDown("Fire1"))
//        {
//            if (!CastFireTouch(Input.mousePosition))
//            {
//                Debug.Log("아무것도 없다!!");
//            }
//            if (_nowBulletCount <= 0)
//            {
//                _isReload = true;
//                return;
//            }
//            else
//            {
//                _uiMiniInfoBox.SetMagazineRate(--_nowBulletCount);
//            }


//        }

//        float CameraY = Input.GetAxisRaw("Horizontal");
//        //float mz = Input.GetAxisRaw("Vertical");
//        //transform.Translate(Vector3.forward * mz * _moveSpeed * Time.deltaTime);
//        _actCam.transform.Rotate(0, _rotY * CameraY * Time.deltaTime, 0);
//    }

//    public void TakeXp(int xp)
//    {
//        _nowXp += xp;
//        if (_nowXp >= _nextXp)
//        {
//            // 레벨업
//            UIMiniInfoBox box = UIManager._instance.Get<UIMiniInfoBox>(InGameUIName.MiniInfoBox);
//            SetLevelUp(_nowlevel++, box);
//            if (_uiMiniInfoBox != null)
//            {
//                _uiMiniInfoBox.OpenBox(this);
//            }
//        }
//        else
//        {
//            if (_uiMiniInfoBox != null)
//            {
//                _uiMiniInfoBox.SetXpRate(_xpRate);

//            }
//        }

//    }

//    public void InitSetData(string name, int level, List<Transform> list, UIMiniInfoBox infoBox)
//    {
//        TableBase tb = GameTableManager._instance.Get(TableName.LevelUPInfoTable);

//        int att = tb.ToI(level, LevelUpTable.Index.AttPow.ToString());
//        int def = tb.ToI(level, LevelUpTable.Index.DefPow.ToString());
//        _nowHP = tb.ToI(level, LevelUpTable.Index.HP.ToString()); ;
//        _preXp = tb.ToI(level, LevelUpTable.Index.Exp.ToString());
//        _nextXp = tb.ToI(level + 1, LevelUpTable.Index.Exp.ToString());
//        _level = level;
//        InitializeDate(name, att, def, _nowHP);

//        _actCam = Camera.main.GetComponent<ActionCamaraObj>();
//        _uiMiniInfoBox = infoBox;
//        _uiMiniInfoBox.OpenBox(this);

//        _nowBulletCount = _maxBulletCount;
//        _PassReloadTime = 0;
//        _isReload = false;

//        _movementPointList = list;
//    }


//    public void SetLevelUp(int level, UIMiniInfoBox infoBox)
//    {
//        TableBase tb = GameTableManager._instance.Get(TableName.LevelUPInfoTable);

//        int att = tb.ToI(level, LevelUpTable.Index.AttPow.ToString());
//        int def = tb.ToI(level, LevelUpTable.Index.DefPow.ToString());
//        _nowHP = tb.ToI(level, LevelUpTable.Index.HP.ToString()); ;
//        _preXp = tb.ToI(level, LevelUpTable.Index.Exp.ToString());
//        _nextXp = tb.ToI(level + 1, LevelUpTable.Index.Exp.ToString());
//        _level = level;

//        InitializeDate(_name, att, def, _nowHP);

//        _uiMiniInfoBox = infoBox;
//        _uiMiniInfoBox.OpenBox(this);
//    }

//    public void StatMovement()
//    {
//        StartCoroutine(BetweenPhaseMovemet());
//    }

//    IEnumerator BetweenPhaseMovemet()
//    {


//        IngameManager._instance.PlayGame();
//        yield return null;
//    }


//    bool CastFireTouch(Vector3 touchPos)
//    {
//        RaycastHit rHit;
//        Ray ray = _actCam._myCam.ScreenPointToRay(touchPos);

//        int lMask = 1 << LayerMask.NameToLayer("Enemy");
//        lMask |= 1 << LayerMask.NameToLayer("Map");
//        if (Physics.Raycast(ray, out rHit, _attactDistance, lMask))
//        {
//            switch (rHit.transform.tag)
//            {
//                case "Terrain":
//                    //Debug.Log("Map에 맞았습니다..");
//                    StartEffect(rHit.point, EffectType.MapHit);
//                    break;
//                case "Topographical":
//                    //Debug.Log("지형 오브젝트에 닿았습니다..");
//                    StartEffect(rHit.point, EffectType.TerrainTopographical);
//                    break;
//                case "EnHead":
//                case "EnBody":
//                    Debug.Log(rHit.transform.tag);
//                    StartEffect(rHit.point, EffectType.EnemyHit);
//                    StrikeDetectSensor sensor = rHit.transform.GetComponent<StrikeDetectSensor>();
//                    sensor.TouchTheSensor(_finishedDamage, transform);
//                    break;
//                default:
//                    Debug.Log(rHit.transform.name + "의 Tag가 이상합니다. 확인바랍니다.");
//                    break;
//            }
//            return true;
//        }

//        return false;
//    }

//    void StartEffect(Vector3 Point, EffectType type)
//    {
//        GameObject prefab = ResPoolManager._instance.GetEffPrefab(type);
//        GameObject go = Instantiate(prefab, Point, Quaternion.identity);
//        Destroy(go, 4);
//    }

//    void Hitting(int damage)
//    {
//        int finalDam = damage - _finishedDefence;
//        finalDam = (finalDam <= 0) ? 1 : finalDam;
//        _nowHP -= finalDam;
//        if (_nowHP <= 0)
//        {
//            _nowHP = 0;
//            _isDead = true;
//            GetComponent<CapsuleCollider>().enabled = false;
//            Debug.Log("YOU DIE");
//        }
//        _uiMiniInfoBox.SetHpRate(_hpRate);
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.CompareTag("DamageZone"))
//        {
//            _actCam.StartHitShake(1);
//            Debug.Log("맞았음");
//            DamageDetectZone enemy = other.GetComponent<DamageDetectZone>();
//            Hitting(enemy._finishedDamage);

//        }
//    }
//}
//// 리지드바디는 물리적충격을 감지하는 경우쓴다.
//// 내가 죽었을때 debug로 다이 메세지
//// text mesh Pro 로 한글 폰트 만들기 Sampling point size 커스터마이징size 16 - 캐리터셋 커스텀레인지
