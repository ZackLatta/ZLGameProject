using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using System.IO;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using System.Dynamic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime;




namespace ZLGameProject;

/// <summary>
/// Temporary bullet class
/// </summary>
public class TempRectBullet : TempBullet
{
    public BoundingPolygon HitBox;

    public BoundingCircle HitCircle;

    public Vector2 WidthHeight;



    public TempRectBullet(Texture2D pixel, bool breakable, Vector2 position, int width, int height, Vector2 velocity, int damage, bool istracking, float minmaxangle) : base(pixel, breakable, damage, istracking, minmaxangle)
    {
        Position = position;
        //var Hitsox = new BoundingRectangle(position, width, height);
        HitBox = new BoundingPolygon(new Vector2(position.X + width/2, position.Y + height/2), new List<Vector2>{position, 
                                                                                                new Vector2(position.X + width, Position.Y),
                                                                                                new Vector2(position.X + width, position.Y + height),
                                                                                                new Vector2(position.X, position.Y + height)
                                                                                                });
        HitCircle = new BoundingCircle(position, (float)Math.Sqrt(Math.Pow(width,2) + Math.Pow(height,2))/2);
        WidthHeight = new Vector2(width, height);
        Velocity = velocity;
        if(IsTracking == false)
        {
            TEMPANGLE = 0;
        } 
    }

    /// <summary>
    /// Updates the state of the bullet
    /// </summary>
    public override void Update(GameTime gameTime, Player p)
    {
        if (IsTracking)
        {
            TEMPANGLE = GetAngle(p.Soul);
        }
        if(p.Soul.HasSwung && !WasHit)
        {
            if(CollisionHelper.Collides(p.Soul.SoulBoundingCircle, HitCircle) && CollisionHelper.Collides(HitBox, p.Soul.SwordHitCircle))
            {
                SyncHitBoxWithObject(TEMPANGLE);
                p.Soul.AddReflectVelocity(5);
                WasHit = true;

            }

        }


        if (!p.Soul.OnCoolDown)
        {
            WasHit = false;
        }

        if(!p.Invunerable && CollisionHelper.Collides(p.Soul.SoulBoundingCircle, HitCircle) && CollisionHelper.Collides(HitBox, p.Soul.SoulBoundingCircle))
        {
            p.CurrentHealth -= _damage;
            p.Invunerable = true;
        }
        if(CollisionHelper.Collides(p.Soul.SoulBoundingCircle, HitCircle) && CollisionHelper.Collides(HitBox, p.Soul.SoulBoundingCircle))
        {
            isColliding = true;
        }
        else
        {
            isColliding = false;
        }



        if(CollisionHelper.Collides(p.Soul.SoulBoundingCircle, HitCircle))
        {
           SyncHitBoxWithObject(TEMPANGLE - TEMPPREVANGLE);
           
        }
        TEMPPREVANGLE = TEMPANGLE;

        MoveBullet(TEMPANGLE, p.Soul, (float)gameTime.ElapsedGameTime.TotalSeconds);

    }

    /// <summary>
    /// Draws the bullet
    /// </summary>
    /// <param name="spriteBatch">the spriteBatch to draw with</param>
    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_pixel, Position, new Rectangle(0, 0, (int)WidthHeight.X, (int)WidthHeight.Y), Color.White, TEMPANGLE, WidthHeight/2, 1f, SpriteEffects.None, 0f);

        if(isColliding == true)
        {
       //     DrawPolygon(spriteBatch, _pixel, HitBox.Corners, Color.Red);
        }
        else
        {
        //    DrawPolygon(spriteBatch, _pixel, HitBox.Corners, Color.Purple);
        }



    }

    public override bool CollidesWithPlayer(PlayerSoul p)
    {
        return CollisionHelper.Collides(p.SoulBoundingCircle, HitBox);
    }


    /// <summary>
    /// Syncs angle and position with the object
    /// </summary>
    /// <param name="angle">the current angle delta - the previous angle delta, if it is 0, then that means that the angle has been changed</param>
    public void SyncHitBoxWithObject(float angle)
    {
        var previousCenter = HitBox.Center;
        HitBox.Center = Position;
        var moveDelta = HitBox.Center - previousCenter;

        float delta =  MathHelper.WrapAngle(TEMPANGLE - HitBox.CurrentAngle);
        Matrix translation = Matrix.CreateTranslation(moveDelta.X, moveDelta.Y, 0f);
        for(int i = 0; i < HitBox.Corners.Length; i++)
        {
            HitBox.Corners[i] = Vector2.Transform(HitBox.Corners[i], translation);
        }
        if(angle != 0)
        {

            translation = Matrix.CreateTranslation(-HitBox.Center.X, -HitBox.Center.Y, 0f);
            translation *= Matrix.CreateRotationZ(MathHelper.WrapAngle(delta));
            translation *= Matrix.CreateTranslation(HitBox.Center.X, HitBox.Center.Y, 0f);
            for(int i = 0; i < HitBox.Corners.Length; i++)
            {
                HitBox.Corners[i] = Vector2.Transform(HitBox.Corners[i], translation);
            }
            HitBox.SetNormals();
 
        }
        HitBox.CurrentAngle = TEMPANGLE;
    }


    public override void MoveBullet(float angle, PlayerSoul p, float gt)
    {
        base.MoveBullet(angle, p, gt);
        HitCircle.Center = Position;

    }

    /*
        **DEBUGGING METHODs GENERATED BY AI, ONLY PURPOSE IS TO MAKE SURE HITBOXES ARE CORRECTLY DRAWN**
    */
    public static void DrawLine(SpriteBatch spriteBatch, Texture2D pixel, Vector2 start, Vector2 end, Color color, float thickness = 1f)
    {
        Vector2 edge = end - start;
        // Calculate the angle of the line in radians
        float angle = (float)Math.Atan2(edge.Y, edge.X);
        float length = edge.Length();

        spriteBatch.Draw(
            pixel,
            start,
            null,
            color,
            angle,
            new Vector2(0f, 0.5f), // Origin at the vertical center of the left edge so thickness scales evenly
            new Vector2(length, thickness),
            SpriteEffects.None,
            0f
        );
    }

    public static void DrawPolygon(SpriteBatch spriteBatch, Texture2D pixel, Vector2[] vertices, Color color, float thickness = 1f)
    {
        if (vertices.Length < 2) return;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector2 start = vertices[i];
            // Wrap around to index 0 on the final vertex to close the shape
            Vector2 end = vertices[(i + 1) % vertices.Length]; 
            DrawLine(spriteBatch, pixel, start, end, color, thickness);
        }
    }


}