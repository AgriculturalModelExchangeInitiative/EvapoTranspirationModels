
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylor.DomainClass
                                {
                                    public class SticsPriestleyTaylorAuxiliaryVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _psychrometricConstant = new VarInfo();
                                        static VarInfo _slopeVapourPressure = new VarInfo();
                                        static VarInfo _netRadiationEquivalentEvaporation = new VarInfo();
                                        static VarInfo _equilibriumEvaporation = new VarInfo();

                                        static SticsPriestleyTaylorAuxiliaryVarInfo()
                                        {
                                            SticsPriestleyTaylorAuxiliaryVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorAuxiliary Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorAuxiliary";}
                                        }

                                        public static  VarInfo psychrometricConstant
                                        {
                                            get { return _psychrometricConstant;}
                                        }

                                        public static  VarInfo slopeVapourPressure
                                        {
                                            get { return _slopeVapourPressure;}
                                        }

                                        public static  VarInfo netRadiationEquivalentEvaporation
                                        {
                                            get { return _netRadiationEquivalentEvaporation;}
                                        }

                                        public static  VarInfo equilibriumEvaporation
                                        {
                                            get { return _equilibriumEvaporation;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _psychrometricConstant.Name = "psychrometricConstant";
                                            _psychrometricConstant.Description = "psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10";
                                            _psychrometricConstant.MaxValue = 1;
                                            _psychrometricConstant.MinValue = -1;
                                            _psychrometricConstant.DefaultValue = -1D;
                                            _psychrometricConstant.Units = "mbar degC-1";
                                            _psychrometricConstant.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _slopeVapourPressure.Name = "slopeVapourPressure";
                                            _slopeVapourPressure.Description = "slope of the saturation vapour pressure curve; STICS delt or deltat";
                                            _slopeVapourPressure.MaxValue = 100;
                                            _slopeVapourPressure.MinValue = 0;
                                            _slopeVapourPressure.DefaultValue = -1D;
                                            _slopeVapourPressure.Units = "mbar degC-1";
                                            _slopeVapourPressure.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _netRadiationEquivalentEvaporation.Name = "netRadiationEquivalentEvaporation";
                                            _netRadiationEquivalentEvaporation.Description = "net radiation expressed as a water depth; STICS rnet in calceeq.f90";
                                            _netRadiationEquivalentEvaporation.MaxValue = 30;
                                            _netRadiationEquivalentEvaporation.MinValue = -10;
                                            _netRadiationEquivalentEvaporation.DefaultValue = -1D;
                                            _netRadiationEquivalentEvaporation.Units = "mm d-1";
                                            _netRadiationEquivalentEvaporation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _equilibriumEvaporation.Name = "equilibriumEvaporation";
                                            _equilibriumEvaporation.Description = "equilibrium evaporation; STICS eeq";
                                            _equilibriumEvaporation.MaxValue = 30;
                                            _equilibriumEvaporation.MinValue = -10;
                                            _equilibriumEvaporation.DefaultValue = -1D;
                                            _equilibriumEvaporation.Units = "mm d-1";
                                            _equilibriumEvaporation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }