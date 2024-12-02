using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
public class TableBase : MonoBehaviour
{
    Dictionary<string, Dictionary<string,string>> _docList;

    public int _count
    {
        get { return _docList.Count; }
    }

    public virtual void Load(string Data)  //상속한애가내용가지고잇음
	{
        _docList = new Dictionary<string, Dictionary<string, string>>();
    }

    protected void Add<T>(string index, string columName, string value) //딕션어리에 추가하는애 다른곳에서사용<T>는 테이블네임사용
	{
        // 스플릿을 써야한다. 
        if (!_docList.ContainsKey(index))
        {
            Dictionary<string, string> field = new Dictionary<string, string>(); //딕션어리만들고 메모리할당
			field.Add(columName,value);

            _docList.Add(index, field);
        }
        else
        {
            if (!_docList[index].ContainsKey(columName)) //같은이름의 키가없으면
			{
                _docList[index].Add(columName, value);
            }
            else
            {
                Debug.LogFormat("{0}의 Index({1}), columName({2})", typeof(T).Name , index, columName);
            }
        }
    }

    public List<string> GetIndexList()
    {
        List<string> indexList = new List<string>();
        foreach (string id in _docList.Keys)
        {
            indexList.Add(id);
        }

        return indexList;
    }
    
    public string ToS(string index, string columName)  //테이블안에있는벨류가져오는함수 
	{
        string findValue = string.Empty;
        if (_docList.ContainsKey(index))
        {
            _docList[index].TryGetValue(columName, out findValue);
        }


        return findValue;
    }    

    public string ToS(int index, string columName)
    {
        string findValue = ToS(index.ToString(), columName);
        return findValue;
    }

    public int ToI(string index, string columName)
    {
        string findValue = ToS(index, columName);
        int val = 0;
        int.TryParse(findValue, out val);
        return val;
    }

    public int ToI(int index, string columName)
    {
        int val = ToI(index.ToString(), columName);
        return val;
    }
}
