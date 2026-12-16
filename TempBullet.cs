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


namespace ZLGameProject;

/// <summary>
/// Temporary bullet class
/// </summary>
public abstract class TempBullet
{   
    protected int _damage;
    public bool IsBreakable;

    protected Texture2D _pixel;

    public Vector2 Position;

    public Vector2 Velocity;

    protected Color _color;   
    
    public bool WasHit;
    public bool isColliding;
    public bool TEMPHASCOLLIDED;
    public float TEMPANGLE;
    public float TEMPPREVANGLE;
    public float speed = 250;
    public bool IsTracking;

    public float MinMaxAngle;

    public TempBullet(Texture2D pixel, bool breakable, int damage, bool istracking, float minmaxangle)
    {
        _pixel = pixel;
        IsBreakable = breakable;
        if(IsBreakable == true)
        {
            _color = Color.Yellow;
        }
        else
        {
            _color = Color.White;
        }
        _damage = damage;
        if (istracking)
        {
            IsTracking = true;
            MinMaxAngle = minmaxangle;
        }
    }

    /// <summary>
    /// creates the related TempBullet content
    /// </summary>
    /// <param name="content">content manager to load with</param>
    public virtual void LoadContent(ContentManager content)
    {
        
    }

    /// <summary>
    /// Updates the state of TempBullet
    /// </summary>
    public virtual void Update(GameTime gameTime, Player p)
    {

    }
    

    /// <summary>
    /// Draws the button
    /// </summary>
    /// <param name="spriteBatch">the spriteBatch to draw with</param>
    public virtual void Draw(SpriteBatch spriteBatch)
    {

    }

    public virtual bool CollidesWithPlayer(PlayerSoul p)
    {
        return false;
    }




    /// <summary>
    /// gets the angle towards the player
    /// </summary>
    /// <param name="p">player soul</param>
    /// <returns>angle</returns>
    public float GetAngle(PlayerSoul p)
    {
        ///uses Atan2 to get the angle in the quadrant 
        float targetangle = (float)Math.Atan2(p.Position.Y - Position.Y, p.Position.X - Position.X);
        float diff = MathHelper.WrapAngle(targetangle - TEMPPREVANGLE);
        return MathHelper.WrapAngle(TEMPPREVANGLE + (float)Math.Clamp(diff, -MinMaxAngle,MinMaxAngle));
    }

    public virtual void MoveBullet(float angle, PlayerSoul p, float gt)
    {
        Vector2 forward = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        Position += forward  * speed * gt;
        //HitCircle.Center = Position;

    }
}