// ! Makes evil red squiggly lines on Jetbrains Rider because their C# analyser is not up to date enough for new C# 14 features 
// ! like implicit extensions. I can't ignore them it will make me go crazy, but the code builds
/*using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary;

public static class Vector2Extensions
{
	private const float DefaultEpsilon = 1e-3f; // 0.001
	
	// Instance-style extensions (called as vector.IsZero())
	extension(Vector2 vector)
	{
		public bool IsZero(float epsilon = DefaultEpsilon)
			=> vector.LengthSquared() < epsilon * epsilon;

		public bool IsZeroX(float epsilon = DefaultEpsilon)
			=> Math.Abs(vector.X) < epsilon;

		public bool IsZeroY(float epsilon = DefaultEpsilon)
			=> Math.Abs(vector.Y) < epsilon;

		public bool IsApproximately(Vector2 other, float epsilon = DefaultEpsilon)
			=> (vector - other).LengthSquared() < epsilon * epsilon;

		public Vector2 SnapToZero(float epsilon = DefaultEpsilon)
			=> vector.IsZero(epsilon) ? Vector2.Zero : vector;
	}

	// Static-style extensions — called as Vector2.DirectionRight, etc.
	extension(Vector2)
	{
	public static Vector2 DirectionRight => new Vector2(1, 0);
	public static Vector2 DirectionLeft => new Vector2(-1, 0);
	public static Vector2 DirectionUp => new Vector2(0, -1);
	public static Vector2 DirectionDown => new Vector2(0, 1);
	}
}*/
using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary;

public static class Vector2Extensions
{
	private const float DefaultEpsilon = 1e-3f; // 0.001

	public static bool IsZero(this Vector2 vector, float epsilon = DefaultEpsilon)
		=> vector.LengthSquared() < epsilon * epsilon;
	
	public static bool IsZeroX(this Vector2 vector, float epsilon = DefaultEpsilon)
		=> Math.Abs(vector.X) < epsilon;
	
	public static bool IsZeroY(this Vector2 vector, float epsilon = DefaultEpsilon)
		=> Math.Abs(vector.Y) < epsilon;
	
	public static bool IsApproximately(this Vector2 vectorA, Vector2 vectorB, float epsilon = DefaultEpsilon)
		=> (vectorA - vectorB).LengthSquared() < epsilon * epsilon;
	
	public static Vector2 SnapToZero(this Vector2 vector, float epsilon = DefaultEpsilon)
		=> vector.IsZero(epsilon) ? Vector2.Zero : vector;
	
	public static Vector2 DirectionRight()
		=> new Vector2(1, 0);
	public static Vector2 DirectionLeft()
		=> new Vector2(-1, 0);
	public static Vector2 DirectionUp()
		=> new Vector2(0, -1);
	public static Vector2 DirectionDown()
		=> new Vector2(0, 1);
}