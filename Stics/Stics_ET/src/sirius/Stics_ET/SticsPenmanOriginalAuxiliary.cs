
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanOriginal.DomainClass
                {
                    public class SticsPenmanOriginalAuxiliary : ICloneable, IDomainClass
                    {
                        private double _psychrometricConstant;
                        private double _latentHeat;
                        private double _slopeVapourPressure;
                        private double _saturationDeficit;
                        private double _saturationVapourPressure;
                        private double _extraterrestrialRadiation;
                        private double _solarDeclination;
                        private double _insolationFraction;
                        private double _netLongwaveRadiation;
                        private double _netRadiation;
                        private ParametersIO _parametersIO;

                        public SticsPenmanOriginalAuxiliary()
                        {
                            _parametersIO = new ParametersIO(this);
                        }

                        public SticsPenmanOriginalAuxiliary(SticsPenmanOriginalAuxiliary toCopy, bool copyAll) // copy constructor 
                        {
                            if (copyAll)
                            {
                                        psychrometricConstant = toCopy.psychrometricConstant;
                                        latentHeat = toCopy.latentHeat;
                                        slopeVapourPressure = toCopy.slopeVapourPressure;
                                        saturationDeficit = toCopy.saturationDeficit;
                                        saturationVapourPressure = toCopy.saturationVapourPressure;
                                        extraterrestrialRadiation = toCopy.extraterrestrialRadiation;
                                        solarDeclination = toCopy.solarDeclination;
                                        insolationFraction = toCopy.insolationFraction;
                                        netLongwaveRadiation = toCopy.netLongwaveRadiation;
                                        netRadiation = toCopy.netRadiation;
                                    }
                                }

                                public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
                                public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }
                                public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }
                                public double saturationDeficit
    {
        get { return this._saturationDeficit; }
        set { this._saturationDeficit= value; } 
    }
                                public double saturationVapourPressure
    {
        get { return this._saturationVapourPressure; }
        set { this._saturationVapourPressure= value; } 
    }
                                public double extraterrestrialRadiation
    {
        get { return this._extraterrestrialRadiation; }
        set { this._extraterrestrialRadiation= value; } 
    }
                                public double solarDeclination
    {
        get { return this._solarDeclination; }
        set { this._solarDeclination= value; } 
    }
                                public double insolationFraction
    {
        get { return this._insolationFraction; }
        set { this._insolationFraction= value; } 
    }
                                public double netLongwaveRadiation
    {
        get { return this._netLongwaveRadiation; }
        set { this._netLongwaveRadiation= value; } 
    }
                                public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }

                                public string Description
                                {
                                    get { return "SticsPenmanOriginalAuxiliary of the component";}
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
                                     _psychrometricConstant = default(double);
                                     _latentHeat = default(double);
                                     _slopeVapourPressure = default(double);
                                     _saturationDeficit = default(double);
                                     _saturationVapourPressure = default(double);
                                     _extraterrestrialRadiation = default(double);
                                     _solarDeclination = default(double);
                                     _insolationFraction = default(double);
                                     _netLongwaveRadiation = default(double);
                                     _netRadiation = default(double);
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