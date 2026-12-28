using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
//using MonoGameLibrary.Log;


namespace MonoGameLibrary;

public class StateMachine
{
	private State _currentState;
	private Dictionary<Type, State> _states = new();

	public StateMachine(List<State> states)
	{
		foreach (State state in states)
		{
			_states[state.GetType()] = state;
		}

		CurrentState = states[0];
		CurrentState.Enter();
	}

	public State CurrentState
	{
		get => _currentState;
		protected set => _currentState = value;
	}

	public void Update(GameTime gameTime)
	{
		CurrentState.Update(gameTime);
	}

	public void Transition(Type newState)
	{
		// System not robust enough to handle tons of log messages over short periods (eg: rapid state switching), 
		// Proposed 1st solution: Time lockout between logging either at the logger level or at the state level (individual log checks, to not lock out readings from other areas)
		//     - Problem:  Data could get lost defeating the point of the logger
		if(_states.TryGetValue(newState, out State state))
		{
			if (state == CurrentState)
			{
//				Logger.Log("Redundant attempt to transition to state ", LogLevel.Warning);
			}
			else
			{
				CurrentState.Exit();
				CurrentState = state;
				CurrentState.Enter();
			}
		}
		else
		{
//			throw new KeyNotFoundException("No state with name: " + nameof(newState));
		}
	}
}
