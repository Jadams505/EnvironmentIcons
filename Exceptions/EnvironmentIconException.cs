using System;

namespace EnvironmentIcons.Exceptions;

public class EnvironmentIconException : Exception
{
	public EnvironmentIconException() : base()
	{
		
	}

	public EnvironmentIconException(string? message) : base(message)
	{

	}

	public EnvironmentIconException(string? message, Exception? innerException) : base(message, innerException)
	{

	}
}
