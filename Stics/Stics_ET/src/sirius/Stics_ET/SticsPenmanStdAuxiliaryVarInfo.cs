
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                                {
                                    public class SticsPenmanStdAuxiliaryVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _netRadiation = new VarInfo();
                                        static VarInfo _slopeVapourPressure = new VarInfo();
                                        static VarInfo _saturationDeficit = new VarInfo();
                                        static VarInfo _psychrometricConstant = new VarInfo();

                                        static SticsPenmanStdAuxiliaryVarInfo()
                                        {
                                            SticsPenmanStdAuxiliaryVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanStdAuxiliary Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanStdAuxiliary";}
                                        }

                                        public static  VarInfo netRadiation
                                        {
                                            get { return _netRadiation;}
                                        }

                                        public static  VarInfo slopeVapourPressure
                                        {
                                            get { return _slopeVapourPressure;}
                                        }

                                        public static  VarInfo saturationDeficit
                                        {
                                            get { return _saturationDeficit;}
                                        }

                                        public static  VarInfo psychrometricConstant
                                        {
                                            get { return _psychrometricConstant;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _netRadiation.Name = "netRadiation";
                                            _netRadiation.Description = "net radiation; STICS rnetpen, protocol NETRAD";
                                            _netRadiation.MaxValue = 40;
                                            _netRadiation.MinValue = -20;
                                            _netRadiation.DefaultValue = 2.2186;
                                            _netRadiation.Units = "MJ m-2 d-1";
                                            _netRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _slopeVapourPressure.Name = "slopeVapourPressure";
                                            _slopeVapourPressure.Description = "slope of the saturation vapour pressure curve; STICS deltat";
                                            _slopeVapourPressure.MaxValue = 100;
                                            _slopeVapourPressure.MinValue = 0;
                                            _slopeVapourPressure.DefaultValue = 1.0975;
                                            _slopeVapourPressure.Units = "mbar degC-1";
                                            _slopeVapourPressure.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _saturationDeficit.Name = "saturationDeficit";
                                            _saturationDeficit.Description = "saturation vapour pressure deficit; STICS dsat";
                                            _saturationDeficit.MaxValue = 100;
                                            _saturationDeficit.MinValue = 0;
                                            _saturationDeficit.DefaultValue = 7.0375;
                                            _saturationDeficit.Units = "mbar";
                                            _saturationDeficit.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _psychrometricConstant.Name = "psychrometricConstant";
                                            _psychrometricConstant.Description = "psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10";
                                            _psychrometricConstant.MaxValue = 1;
                                            _psychrometricConstant.MinValue = -1;
                                            _psychrometricConstant.DefaultValue = -1D;
                                            _psychrometricConstant.Units = "mbar degC-1";
                                            _psychrometricConstant.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }