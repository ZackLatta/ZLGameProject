using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace ZLGameProject;

///
/// A static library for detecting collisions
/// 
public static class CollisionHelper
{
    /// <summary>
    /// Detects the collision between two BoundingCircles
    /// </summary>
    /// <param name="a">the first bounding circle</param>
    /// <param name="b">the second bounding circle</param>
    /// <returns>True for collision</returns>
    public static bool Collides(BoundingCircle a, BoundingCircle b)
    {
        //computationally less pricey than Math.Sqrt
        return Math.Pow(a.Radius + b.Radius, 2)>= Math.Pow(a.Center.X - b.Center.X, 2) + Math.Pow(a.Center.Y - b.Center.Y, 2);
    }

    /// <summary>
    /// Detects collisions between two bounding rectangles
    /// </summary>
    /// <param name="a">first rectangle</param>
    /// <param name="b">second rectangle</param>
    /// <returns>True for collision, false otherwise</returns>
    public static bool Collides(BoundingRectangle a, BoundingRectangle b)
    {
        //checks by seeing if the rectangles are not colliding, then inverts the result
        return !(a.Right < b.Left || a.Left > b.Right || a.Top > b.Bottom || a.Bottom < b.Top);
    }

    /// <summary>
    /// Detects collision between a rectangle and a circle
    /// </summary>
    /// <param name="c">the BoundingCircle</param>
    /// <param name="r">the BoundingRectangle</param>
    /// <returns>whether a collision has occured</returns>
    public static bool Collides(BoundingCircle c, BoundingRectangle r)
    {
        float nearestX = MathHelper.Clamp(c.Center.X, r.Left, r.Right);
        float nearestY = MathHelper.Clamp(c.Center.Y, r.Top, r.Bottom);

        return Math.Pow(c.Radius, 2) >= Math.Pow(c.Center.X - nearestX, 2) + Math.Pow(c.Center.Y - nearestY, 2);
    }

    public static bool Collides(BoundingRectangle r, BoundingCircle c) => Collides(c, r);

    /// <summary>
    /// Detects a collision between two convex polygons
    /// </summary>
    /// <param name="p1">the first polygon</param>
    /// <param name="p2">the second polygon</param>
    /// <returns>true when colliding, false otherwise</returns>
    public static bool Collides(BoundingPolygon p1, BoundingPolygon p2)
    {
        // Check the first polygon's normals
        foreach(var normal in p1.Normals)
        {
            // Determine the minimum and maximum projection 
            // for both polygons
            var mm1 = FindMaxMinProjection(p1, normal);
            var mm2 = FindMaxMinProjection(p2, normal);
            // Test for separation (as soon as we find a separating axis,
            // we know there is no possibility of collision, so we can 
            // exit early)
            if (mm1.Max < mm2.Min || mm2.Max < mm1.Min) return false;
        }
        // Repeat for the second polygon's normals
        foreach (var normal in p2.Normals)
        {
            // Determine the minimum and maximum projection 
            // for both polygons
            var mm1 = FindMaxMinProjection(p1, normal);
            var mm2 = FindMaxMinProjection(p2, normal);
            // Test for separation (as soon as we find a separating axis,
            // we know there is no possibility of collision, so we can 
            // exit early)
            if (mm1.Max < mm2.Min || mm2.Max < mm1.Min) return false;
        }
        // If we reach this point, no separating axis was found
        // and the two polygons are colliding
        return true;
    }

    /// <summary>
    /// Checks to see if a collision has occured between a polygon and a circle using separating axis theory
    /// </summary>
    /// <param name="p">bounding polygon</param>
    /// <param name="c">bounding circle</param>
    /// <returns>if a collision occurs</returns>
    public static bool Collides(BoundingPolygon p, BoundingCircle c)
    {
        //min max for the circle
        MinMax mmc;
        // min max for the polygon
        MinMax mmp;
        // Check the polygon's normals
        foreach(var normal in p.Normals)
        {
            // Determine the minimum and maximum projection 
            // for both shapes
            mmp = FindMaxMinProjection(p, normal);
            mmc = new MinMax(Vector2.Dot(c.Center, normal) - c.Radius, Vector2.Dot(c.Center, normal) + c.Radius);
            // Test for separation (as soon as we find a separating axis,
            // we know there is no possibility of collision, so we can 
            // exit early)
            if (mmp.Max < mmc.Min || mmc.Max < mmp.Min) return false;
        }

        //finds the last axis
        Vector2 closestPoint = FindClosestPoint(c.Center, p.Corners);
        Vector2 axis  = closestPoint - c.Center;
        //in case the center is directly on a corner
        if(axis != Vector2.Zero)
        {
            //checks the last axis
            axis.Normalize();
            mmp = FindMaxMinProjection(p,axis);
            mmc = new MinMax(Vector2.Dot(c.Center, axis) - c.Radius, Vector2.Dot(c.Center, axis) + c.Radius);
            if(mmp.Max < mmc.Min || mmc.Max < mmp.Min) return false;
        }

        
        return true;
    }

    public static bool Collides(BoundingCircle c, BoundingPolygon p) => Collides(p,c);


    private static MinMax FindMaxMinProjection(BoundingPolygon poly, Vector2 axis)
    {
        var projection = Vector2.Dot(poly.Corners[0], axis);
        var max = projection;
        var min = projection;
        for (var i = 1; i < poly.Corners.Length; i++)
        {
            projection = Vector2.Dot(poly.Corners[i], axis);
            max = max > projection ? max : projection;
            min = min < projection ? min : projection;
        }
        return new MinMax(min, max);
    }

    private static Vector2 FindClosestPoint(Vector2 center, Vector2[] verticies)
    {
        Vector2 closestPoint = new();

        foreach (Vector2 v in verticies)
        {
            if (closestPoint == new Vector2())
            {
                closestPoint = v;
                continue;
            }

            if(Vector2.Distance(v,center) < Vector2.Distance(closestPoint, center))
            {
                closestPoint = v;
            }
        }
        return closestPoint;
    }
}