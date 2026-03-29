using UnityEngine;

public static class GenericNotImplementedError<T>
{
    public static T TryGet(T value, string name)
    {
        if(value != null)
        {
            return value;
        }

        Debug.LogError(typeof(T) + " chưa được triển khai trên " + name);
        return default;
    }
}
