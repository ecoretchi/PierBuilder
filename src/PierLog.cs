using System;
using Colossal.Logging;
using UnityEngine;

namespace PierBuilder
{
    internal static class PierLog
    {
        static readonly ILog log=LogManager.GetLogger("PierBuilder").SetShowsErrorsInUI(false);
        internal static void Info(string message){log.Info(message);Debug.Log("PierBuilder: "+message);}
        internal static void Warn(string message){log.Warn(message);Debug.LogWarning("PierBuilder: "+message);}
        internal static void Error(Exception error){log.Error(error);Debug.LogException(error);}
    }
}
