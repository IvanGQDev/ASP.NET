using System;
using System.Text.RegularExpressions;

namespace RoutingExample.CustomConstraints;

public class MonthsCustomConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, 
                     RouteValueDictionary values, RouteDirection routeDirection)
    {
        //Check if the value exists
        if (!values.ContainsKey(routeKey)) //month
        {
            return false;
        }
        Regex regex = new Regex($"^(apr|jul|oct|jan)$");
        string? monthValue = Convert.ToString(values[routeKey]);

        if (regex.IsMatch(monthValue))
        {
            return true; //it's match
        }

        return false; //not a match
        
    }
}
