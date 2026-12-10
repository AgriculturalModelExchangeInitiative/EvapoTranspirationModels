
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanOriginal.DomainClass
                        {
                            public class SticsPenmanOriginalExogenous : ICloneable, IDomainClass
                            {
                                private double _meanTemperature;
                                private double _vapourPressure;
                                private int _dayOfYear;
                                private double _globalRadiation;
                                private double _windSpeed;
                                private ParametersIO _parametersIO;

                                public SticsPenmanOriginalExogenous()
                                {
                                    _parametersIO = new ParametersIO(this);
                                }

                                public SticsPenmanOriginalExogenous(SticsPenmanOriginalExogenous toCopy, bool copyAll) // copy constructor 
                                {
                                    if (copyAll)
                                    {
                                                meanTemperature = toCopy.meanTemperature;
                                                vapourPressure = toCopy.vapourPressure;
                                                dayOfYear = toCopy.dayOfYear;
                                                globalRadiation = toCopy.globalRadiation;
                                                windSpeed = toCopy.windSpeed;
                                            }
                                        }

                                        public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }
                                        public double vapourPressure
    {
        get { return this._vapourPressure; }
        set { this._vapourPressure= value; } 
    }
                                        public int dayOfYear
    {
        get { return this._dayOfYear; }
        set { this._dayOfYear= value; } 
    }
                                        public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }
                                        public double windSpeed
    {
        get { return this._windSpeed; }
        set { this._windSpeed= value; } 
    }

                                        public string Description
                                        {
                                            get { return "SticsPenmanOriginalExogenous of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public virtual IDictionary<string, PropertyInfo> PropertiesDescription
                                        {
                                            get { return _parametersIO.GetCachedProperties(typeof(IDomainClass));}
                                        }

                                        public virtual Boolean ClearValues()
                                        {
                                             _meanTemperature = default(double);
                                             _vapourPressure = default(double);
                                             _dayOfYear = default(int);
                                             _globalRadiation = default(double);
                                             _windSpeed = default(double);
                                            return true;
                                        }

                                        public virtual Object Clone()
                                        {
                                            IDomainClass myclass = (IDomainClass) this.MemberwiseClone();
                                            _parametersIO.PopulateClonedCopy(myclass);
                                            return myclass;
                                        }
                                    }
                                }