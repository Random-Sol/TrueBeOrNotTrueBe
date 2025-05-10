using System;
using System.Collections.Generic;

[Serializable]
public class User
{
    public string Id;
    public string Password;
}

[Serializable]
public class UserList
{
    public List<User> Users = new List<User>();
}