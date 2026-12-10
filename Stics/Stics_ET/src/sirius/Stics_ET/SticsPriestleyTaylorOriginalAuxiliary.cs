
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorOriginal.DomainClass
                {
                    public class SticsPriestleyTaylorOriginalAuxiliary : ICloneable, IDomainClass
                    {
                        private double _psychrometricConstant;
                        private double _slopeVapourPressure;
                        private double _netRadiationEquivalentEvaporation;
                        private double _equilibriumEvaporation;
                        private ParametersIO _parametersIO;

                        public SticsPriestleyTaylorOriginalAuxiliary()
                        {
                            _parametersIO = new ParametersIO(this);
                        }

                        public SticsPriestleyTaylorOriginalAuxiliary(SticsPriestleyTaylorOriginalAuxiliary toCopy, bool copyAll) // copy constructor 
                        {
                            if (copyAll)
                            {
                                        psychrometricConstant = toCopy.psychrometricConstant;
                                        slopeVapourPressure = toCopy.slopeVapourPressure;
                                        netRadiationEquivalentEvaporation = toCopy.netRadiationEquivalentEvaporation;
                                        equilibriumEvaporation = toCopy.equilibriumEvaporation;
                                    }
                                }

                                public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
                                public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }
                                public double netRadiationEquivalentEvaporation
    {
        get { return this._netRadiationEquivalentEvaporation; }
        set { this._netRadiationEquivalentEvaporation= value; } 
    }
                                public double equilibriumEvaporation
    {
        get { return this._equilibriumEvaporation; }
        set { this._equilibriumEvaporation= value; } 
    }

                                public string Description
                                {
                                    get { return "SticsPriestleyTaylorOriginalAuxiliary of the component";}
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
                                     _slopeVapourPressure = default(double);
                                     _netRadiationEquivalentEvaporation = default(double);
                                     _equilibriumEvaporation = default(double);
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