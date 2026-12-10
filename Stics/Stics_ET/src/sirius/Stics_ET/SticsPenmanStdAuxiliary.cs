
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                {
                    public class SticsPenmanStdAuxiliary : ICloneable, IDomainClass
                    {
                        private double _netRadiation;
                        private double _slopeVapourPressure;
                        private double _saturationDeficit;
                        private double _psychrometricConstant;
                        private ParametersIO _parametersIO;

                        public SticsPenmanStdAuxiliary()
                        {
                            _parametersIO = new ParametersIO(this);
                        }

                        public SticsPenmanStdAuxiliary(SticsPenmanStdAuxiliary toCopy, bool copyAll) // copy constructor 
                        {
                            if (copyAll)
                            {
                                        netRadiation = toCopy.netRadiation;
                                        slopeVapourPressure = toCopy.slopeVapourPressure;
                                        saturationDeficit = toCopy.saturationDeficit;
                                        psychrometricConstant = toCopy.psychrometricConstant;
                                    }
                                }

                                public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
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
                                public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }

                                public string Description
                                {
                                    get { return "SticsPenmanStdAuxiliary of the component";}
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
                                     _netRadiation = default(double);
                                     _slopeVapourPressure = default(double);
                                     _saturationDeficit = default(double);
                                     _psychrometricConstant = default(double);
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