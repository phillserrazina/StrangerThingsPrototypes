using System;
using System.Collections.Generic;

using UnityEngine;

public enum CurrencyTypes { Blood, Flesh }

namespace StrangerThings.Gameplay.Entities
{
	public class EntityCurrencyHandler
	{
		// VARIABLES
		private readonly Dictionary<CurrencyTypes, int> currenciesDictionary = new();

        public event Action<CurrencyChangeData> OnCurrencyChanged;

        // METHODS
        public void Add(CurrencyTypes key, int value)
		{
			if (value < 0)
			{
				Debug.LogError("EntityStatsHandler::Add() --- Negative values should not be used here. Use the Spend() function instead");
				return;
			}

			if (currenciesDictionary.ContainsKey(key))
			{
				currenciesDictionary[key] += value;
			}
            else
            {
                currenciesDictionary.Add(key, value);
            }

            OnCurrencyChanged?.Invoke(new(key, value));
        }

		public void Spend(CurrencyTypes key, int value)
		{
            if (value < 0)
            {
                Debug.LogError("EntityStatsHandler::Spend() --- Negative values should not be used here. Use the Add() function instead");
                return;
            }

            if (currenciesDictionary.ContainsKey(key))
			{
				currenciesDictionary[key] -= value;
				currenciesDictionary[key] = Mathf.Max(0, currenciesDictionary[key]);

                OnCurrencyChanged?.Invoke(new(key, value));
            }
        }

		public int Get(CurrencyTypes key)
		{
			if (currenciesDictionary.ContainsKey(key))
			{
				return currenciesDictionary[key];
			}

			return 0;
		}
    }

    public struct CurrencyChangeData
    {
        // VARIABLES
        public CurrencyTypes Stat;
        public int Value;

        // CONSTRUCTOR
        public CurrencyChangeData(CurrencyTypes stat, int value)
        {
            Stat = stat;
            Value = value;
        }
    }
}