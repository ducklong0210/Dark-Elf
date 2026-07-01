using UnityEngine;

public static class GenericNotImplementedError<T>
{
    /// <summary>
    /// Trả về giá trị nếu không null, ngược lại log lỗi.
    /// </summary>
    public static T TryGet(T value, string name)
    {
        if (value != null)
        {
            return value;
        }

        Debug.LogError(typeof(T) + " chưa được triển khai trên " + name);
        return default;
    }
}