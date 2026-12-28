using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Graphics;

public struct RectangleF : IEquatable<RectangleF>
{
	private const float DefaultEpsilon = 1e-3f; 
	private static RectangleF emptyRectangleF;
	
	public float X;
	public float Y;
	public float Width;
	public float Height;

	public static RectangleF Empty => RectangleF.emptyRectangleF;
	
	public float Left => this.X;
	public float Right => this.X + this.Width;
	public float Top => this.Y;
	public float Bottom => this.Y + this.Height;
	
	public bool IsEmpty => this.Width == 0 && this.Height == 0 && this.X == 0 && this.Y == 0;
	
	public Vector2 Location
	{
		get => new Vector2(this.X, this.Y);
		set
		{
			this.X = value.X;
			this.Y = value.Y;
		}
	}
	
	public Vector2 Size
	{
		get => new Vector2(this.Width, this.Height);
		set
		{
			this.Width = value.X;
			this.Height = value.Y;
		}
	}
	
	public Vector2 Center => new Vector2(this.X + this.Width / 2f, this.Y + this.Height / 2f);
	
	internal string DebugDisplayString
	{
		get => $"{(object) this.X}  {(object) this.Y}  {(object) this.Width}  {(object) this.Height}";
	}
	
	public RectangleF(float x, float y, float width, float height)
	{
		X = x;
		Y = y;
		Width = width;
		Height = height;
	}
	
	public static bool operator ==(RectangleF a, RectangleF b)
	{
		return FloatEquality(a.X, b.X)
			&& FloatEquality(a.Y, b.Y)
			&& FloatEquality(a.Width, b.Width)
			&& FloatEquality(a.Height, b.Height);
			/*Math.Abs(a.X - b.X) < DefaultEpsilon
		       && Math.Abs(a.Y - b.Y) < DefaultEpsilon
		       && Math.Abs(a.Width - b.Width) < DefaultEpsilon
		       && Math.Abs(a.Height - b.Height) < DefaultEpsilon;*/
	}
	
	public static bool operator !=(RectangleF a, RectangleF b) => !(a == b);

	private static bool FloatEquality(float a, float b, float epsilon = DefaultEpsilon)
	{
		return Math.Abs(a - b) < epsilon;
	}
	
	public bool Contains(int x, int y)
	{
		return this.X <= x 
		       && x < this.X + this.Width 
		       && this.Y <= y 
		       && y < this.Y + this.Height;
	}
	
	public bool Contains(float x, float y)
	{
		return this.X <= x 
		       && x < this.X + this.Width 
		       && this.Y <= y 
		       && y < this.Y + this.Height;
	}
	
	public bool Contains(Vector2 value)
	{
		return this.X <= value.X 
		       &&  value.X < (this.X + this.Width)
		       && this.Y <=  value.Y 
		       && value.Y < (this.Y + this.Height);
	}
	
	public bool Contains(RectangleF value)
	{
		return this.X <= value.X 
		       && value.X + value.Width <= this.X + this.Width 
		       && this.Y <= value.Y 
		       && value.Y + value.Height <= this.Y + this.Height;
	}

	public void Inflate(int horizontalAmount, int verticalAmount)
	{
		this.X -= horizontalAmount;
		this.Y -= verticalAmount;
		this.Width += horizontalAmount * 2;
		this.Height += verticalAmount * 2;
	}
	
	public void Inflate(float horizontalAmount, float verticalAmount)
	{
		this.X -= horizontalAmount;
		this.Y -= verticalAmount;
		this.Width += horizontalAmount * 2;
		this.Height += verticalAmount * 2;
	}
	
	public bool Intersects(RectangleF other)
	{
		return X < other.X + other.Width && X + Width > other.X &&
		       Y < other.Y + other.Height && Y + Height > other.Y;
	}
	
	public bool Intersects(Rectangle other)
	{
		return X < other.X + other.Width && X + Width > other.X &&
		       Y < other.Y + other.Height && Y + Height > other.Y;
	}
	
	public override bool Equals(object obj) => obj is RectangleF rectangle && this == rectangle;

	/// <summary>
	/// Compares whether current instance is equal to specified <see cref="T:Microsoft.Xna.Framework.Rectangle" />.
	/// </summary>
	/// <param name="other">The <see cref="T:Microsoft.Xna.Framework.Rectangle" /> to compare.</param>
	/// <returns><c>true</c> if the instances are equal; <c>false</c> otherwise.</returns>
	public bool Equals(RectangleF other) => this == other;
	
	public static RectangleF Intersect(RectangleF value1, RectangleF value2)
	{
		RectangleF result;
		RectangleF.Intersect(ref value1, ref value2, out result);
		return result;
	}
	
	public static void Intersect(ref RectangleF value1, ref RectangleF value2, out RectangleF result)
	{
		if (value1.Intersects(value2))
		{
			float innerRight = Math.Min(value1.X + value1.Width, value2.X + value2.Width);
			float innerLeft = Math.Max(value1.X, value2.X);
			float innerTop = Math.Max(value1.Y, value2.Y);
			float innerBottom = Math.Min(value1.Y + value1.Height, value2.Y + value2.Height);
			result = new RectangleF(innerLeft, innerTop,
				innerRight - innerLeft, innerBottom - innerTop);
		}
		else
			result = new RectangleF(0, 0, 0, 0);
	}
	
	public void Offset(int offsetX, int offsetY)
	{
		this.X += offsetX;
		this.Y += offsetY;
	}

	/// <summary>
	/// Changes the <see cref="P:Microsoft.Xna.Framework.Rectangle.Location" /> of this <see cref="T:Microsoft.Xna.Framework.Rectangle" />.
	/// </summary>
	/// <param name="offsetX">The x coordinate to add to this <see cref="T:Microsoft.Xna.Framework.Rectangle" />.</param>
	/// <param name="offsetY">The y coordinate to add to this <see cref="T:Microsoft.Xna.Framework.Rectangle" />.</param>
	public void Offset(float offsetX, float offsetY)
	{
		this.X += offsetX;
		this.Y += offsetY;
	}
	
	/// <summary>
	/// Changes the <see cref="P:Microsoft.Xna.Framework.Rectangle.Location" /> of this <see cref="T:Microsoft.Xna.Framework.Rectangle" />.
	/// </summary>
	/// <param name="amount">The x and y components to add to this <see cref="T:Microsoft.Xna.Framework.Rectangle" />.</param>
	public void Offset(Vector2 amount)
	{
		this.X += amount.X;
		this.Y += amount.Y;
	}
	public override string ToString()
	{
		return $"{{X:{this.X.ToString()} Y:{this.Y.ToString()} Width:{this.Width.ToString()} Height:{this.Height.ToString()}}}";
	}

	public Rectangle ToRect()
	{
		return new Rectangle((int)X, (int)Y, (int)Width, (int)Height);
	}
	
	public static RectangleF Union(RectangleF value1, RectangleF value2)
	{
		float outerLeft = Math.Min(value1.X, value2.X);
		float outerTop = Math.Min(value1.Y, value2.Y);
		return new RectangleF(outerLeft, outerTop, Math.Max(value1.Right, value2.Right) - outerLeft, Math.Max(value1.Bottom, value2.Bottom) - outerTop);
	}
	public static void Union(ref RectangleF value1, ref RectangleF value2, out RectangleF result)
	{
		result.X = Math.Min(value1.X, value2.X);
		result.Y = Math.Min(value1.Y, value2.Y);
		result.Width = Math.Max(value1.Right, value2.Right) - result.X;
		result.Height = Math.Max(value1.Bottom, value2.Bottom) - result.Y;
	}
}