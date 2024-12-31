//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using DefineEnums;
////using System.IO;

//public class GameTableManager : MonoBehaviour
//{
//    Dictionary<TableName, TableBase> DataTableList;

//    void Awake()
//    {
//        if (Shared.GameTableManager == null)
//            Shared.GameTableManager = this;
//        DontDestroyOnLoad(gameObject);
//    }
    
//    //public void ClearObject()
//    //{
//    //    // 이펙트 프리펩 전체 제거
//    //    if (_effectPrefabDoc != null && _effectPrefabDoc.Count > 0)
//    //    {
//    //        foreach (GameObject obj in  _effectPrefabDoc.Values)
//    //        {
//    //            Destroy(obj);
//    //        }
//    //        _effectPrefabDoc.Clear();
//    //    }
//    //}

//    public void AllLoadTalbes()
//    {
//        DataTableList = new Dictionary<TableName, TableBase>();

//        Load<ResEffectTable>(TableName.ResEffectTable); //ResEffectTable이이름으로 테이블추가  //여기에 로드로 테이블추가하면서 데이터테이블 추가하면됨
//        Load<CharacterInfoTable>(TableName.CharacterInfoTable); //CharacterInfoTable이이름으로 테이블추가
//        Load<LevelUpTable>(TableName.LevelUPInfoTable);
//        Load<UIPrefabTable>(TableName.UIPrefabTable);
//        Load<StageInfoTalbe>(TableName.StageInfoTalbe);
//    }

//	TableBase Load<T>(TableName _Name) where T : TableBase, new()  //테이블베이스상속받고 뉴할당받을시 기본생성자가있을때만사용가능
//	{
//        if (DataTableList.ContainsKey(_Name))
//        {
//            TableBase tBase = DataTableList[_Name];
//            return tBase;
//        }

//        TextAsset textAsset = Resources.Load("Tables/" + _Name.ToString()) as TextAsset; //리소스의 테이블스에서 텍스트파일가져옴
//		if (textAsset != null)
//        {
//            T t = new T();
//            t.Load(textAsset.text);
//            DataTableList.Add(_Name, t);
//        }
        
//        return DataTableList[_Name];
//    }

//    public TableBase Get(TableName _Name)
//    {
//        if (DataTableList.ContainsKey(_Name)) //추가된테이블이있으면  Dictionary<TableName, TableBase> _dataTableList;
//		{
//            return DataTableList[_Name];
//        }
//        return null;
//    }
//}
