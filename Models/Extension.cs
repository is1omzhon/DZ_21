using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.Exteension;

public static class MyExtensions
{
    public static IEnumerable<T> Paginate<T>(this IEnumerable<T> items, int pageNumber, int pageSize)
    {
        if (pageNumber <= 0)
            throw new Exception("Sahifa raqami 1 dan boshlanishi kerak");
        
        if (pageSize <= 0)
            throw new Exception("Sahifa hajmi 0 dan katta bo'lishi kerak");
        
        int boshlash = (pageNumber - 1) * pageSize;
        
        return items.Skip(boshlash).Take(pageSize);
    }
}