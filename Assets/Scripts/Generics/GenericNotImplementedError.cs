using UnityEngine;

public static class GenericNotImplementedError<T>
{
    // kiểm tra các component có bị null không, nếu có log lỗi
    public static T TryGet(T value, string name)
    {
        // trả về giá trị nếu nó không null
        if (value != null)
        {
            return value;
        }

        Debug.LogError(typeof(T) + " chưa được triển khai trên " + name);
        return default;
    }
}