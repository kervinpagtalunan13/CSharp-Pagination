using System;
using System.Linq.Expressions;
using System.Reflection;

public static class Pagination
{
    public static IQueryable<T> Paginate<T>(this IQueryable<T> dbset, PaginationRequestModel paginationRequestModel)
        where T : class
    {
        return dbset
            .OrderBy(paginationRequestModel.OrderList, paginationRequestModel.SortDirection)
            .SearchBy(search: paginationRequestModel.SearchString ?? "", columns: paginationRequestModel.SearchColumns)
            .Skip(paginationRequestModel.PageSize * (paginationRequestModel.PageNumber > 1 ? paginationRequestModel.PageNumber : 0))
            .Take(paginationRequestModel.PageSize);
    }

    private static IQueryable<T> OrderBy<T>(this IQueryable<T> dbset, List<String> columns, SortDirection sortDirection = SortDirection.ASC)
        where T : class
    {
        Type entityType = typeof(T);

        var validColumns = columns.Where(column =>
        {
            var actualProperty = entityType.GetProperty(column, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            return actualProperty != null;
        });

        int index = 0;
        foreach (var column in validColumns)
        {
            if (index == 0)
            {
                dbset = dbset.OrderByProperty(column, sortDirection);
            }
            else
            {
                dbset = dbset.ThenByProperty(column, sortDirection);
            }
            index++;
        }

        return dbset;
    }

    private static IQueryable<T> OrderByProperty<T>(this IQueryable<T> dbset, string propertyName, SortDirection sortDirection = SortDirection.ASC)
        where T : class
    {

        if (String.IsNullOrEmpty(propertyName)) return dbset;

        Type entityType = typeof(T);
        var actualProperty = entityType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (actualProperty is null) return dbset;

        string methodName = sortDirection == SortDirection.DESC ? "OrderByDescending" : "OrderBy";

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.PropertyOrField(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);

        var result = Expression.Call(
        typeof(Queryable),
        methodName,
        new Type[] { typeof(T), property.Type },
        dbset.Expression,
        Expression.Quote(lambda));

        return dbset.Provider.CreateQuery<T>(result);
    }

    private static IQueryable<T> ThenByProperty<T>(this IQueryable<T> dbset, string propertyName, SortDirection sortDirection = SortDirection.ASC)
        where T : class
    {
        if (String.IsNullOrEmpty(propertyName)) return dbset;

        Type entityType = typeof(T);
        var actualProperty = entityType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (actualProperty is null) return dbset;

        string methodName = sortDirection == SortDirection.DESC ? "ThenByDescending" : "ThenBy";

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.PropertyOrField(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);

        var result = Expression.Call(
            typeof(Queryable),
            methodName,
            new Type[] { typeof(T), property.Type },
            dbset.Expression,
            Expression.Quote(lambda));

        return dbset.Provider.CreateQuery<T>(result);
    }

    private static IQueryable<T> SearchBy<T>(this IQueryable<T> dbset, string search, List<String> columns)
        where T : class
    {
        if (String.IsNullOrEmpty(search)) return dbset;

        var parameter = Expression.Parameter(typeof(T), "x");
        MethodInfo toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
        MethodInfo containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

        var loweredSearch = Expression.Constant(search.ToLowerInvariant(), typeof(string));
        Expression? combined = null;

        foreach (var col in columns)
        {
            // build expression for x => (prop != null) && prop.ToLower().Contains(search)
            Expression propertyExpr;
            try
            {
                propertyExpr = Expression.PropertyOrField(parameter, col);
            }
            catch (ArgumentException)
            {
                // property not found; skip
                continue;
            }

            // ensure we have a string representation
            if (propertyExpr.Type != typeof(string))
            {
                var toStringInfo = propertyExpr.Type.GetMethod("ToString", Type.EmptyTypes);
                if (toStringInfo == null) continue;
                propertyExpr = Expression.Call(propertyExpr, toStringInfo);
            }

            // null check: prop != null
            var notNull = Expression.NotEqual(propertyExpr, Expression.Constant(null, typeof(string)));
            // prop.ToLower().Contains(loweredSearch)
            var loweredProp = Expression.Call(propertyExpr, toLowerMethod);
            var containsCall = Expression.Call(loweredProp, containsMethod, loweredSearch);
            var fullCheck = Expression.AndAlso(notNull, containsCall);

            combined = combined == null ? fullCheck : Expression.OrElse(combined, fullCheck);
        }

        if (combined == null) return dbset;

        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
        return dbset.Where(lambda);
    }
}
