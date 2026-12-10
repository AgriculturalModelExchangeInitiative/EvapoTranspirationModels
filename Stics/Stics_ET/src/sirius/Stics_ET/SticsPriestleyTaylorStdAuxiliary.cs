
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorStd.DomainClass
                {
                    public class SticsPriestleyTaylorStdAuxiliary : ICloneable, IDomainClass
                    {
                        private double _slopeVapourPressure;
                        private double _netRadiationEquivalentEvaporation;
                        private double _psychrometricConstant;
                        private double _equilibriumEvaporation;
                        private ParametersIO _parametersIO;

                        public SticsPriestleyTaylorStdAuxiliary()
                        {
                            _parametersIO = new ParametersIO(this);
                        }

                        public SticsPriestleyTaylorStdAuxiliary(SticsPriestleyTaylorStdAuxiliary toCopy, bool copyAll) // copy constructor 
                        {
                            if (copyAll)
                            {
                                        slopeVapourPressure = toCopy.slopeVapourPressure;
                                        netRadiationEquivalentEvaporation = toCopy.netRadiationEquivalentEvaporation;
                                        psychrometricConstant = toCopy.psychrometricConstant;
                                        equilibriumEvaporation = toCopy.equilibriumEvaporation;
                                    }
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
                                public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
                                public double equilibriumEvaporation
    {
        get { return this._equilibriumEvaporation; }
        set { this._equilibriumEvaporation= value; } 
    }

                                public string Description
                                {
                                    get { return "SticsPriestleyTaylorStdAuxiliary of the component";}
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
                                     _slopeVapourPressure = default(double);
                                     _netRadiationEquivalentEvaporation = default(double);
                                     _psychrometricConstant = default(double);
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