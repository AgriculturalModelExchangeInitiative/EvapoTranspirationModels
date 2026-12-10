
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanOriginal.DomainClass
                                {
                                    public class SticsPenmanOriginalAuxiliaryVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _psychrometricConstant = new VarInfo();
                                        static VarInfo _latentHeat = new VarInfo();
                                        static VarInfo _slopeVapourPressure = new VarInfo();
                                        static VarInfo _saturationDeficit = new VarInfo();
                                        static VarInfo _saturationVapourPressure = new VarInfo();
                                        static VarInfo _extraterrestrialRadiation = new VarInfo();
                                        static VarInfo _solarDeclination = new VarInfo();
                                        static VarInfo _insolationFraction = new VarInfo();
                                        static VarInfo _netLongwaveRadiation = new VarInfo();
                                        static VarInfo _netRadiation = new VarInfo();

                                        static SticsPenmanOriginalAuxiliaryVarInfo()
                                        {
                                            SticsPenmanOriginalAuxiliaryVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanOriginalAuxiliary Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanOriginalAuxiliary";}
                                        }

                                        public static  VarInfo psychrometricConstant
                                        {
                                            get { return _psychrometricConstant;}
                                        }

                                        public static  VarInfo latentHeat
                                        {
                                            get { return _latentHeat;}
                                        }

                                        public static  VarInfo slopeVapourPressure
                                        {
                                            get { return _slopeVapourPressure;}
                                        }

                                        public static  VarInfo saturationDeficit
                                        {
                                            get { return _saturationDeficit;}
                                        }

                                        public static  VarInfo saturationVapourPressure
                                        {
                                            get { return _saturationVapourPressure;}
                                        }

                                        public static  VarInfo extraterrestrialRadiation
                                        {
                                            get { return _extraterrestrialRadiation;}
                                        }

                                        public static  VarInfo solarDeclination
                                        {
                                            get { return _solarDeclination;}
                                        }

                                        public static  VarInfo insolationFraction
                                        {
                                            get { return _insolationFraction;}
                                        }

                                        public static  VarInfo netLongwaveRadiation
                                        {
                                            get { return _netLongwaveRadiation;}
                                        }

                                        public static  VarInfo netRadiation
                                        {
                                            get { return _netRadiation;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _psychrometricConstant.Name = "psychrometricConstant";
                                            _psychrometricConstant.Description = "psychrometric constant; STICS gamma";
                                            _psychrometricConstant.MaxValue = 1;
                                            _psychrometricConstant.MinValue = 0;
                                            _psychrometricConstant.DefaultValue = -1D;
                                            _psychrometricConstant.Units = "mbar degC-1";
                                            _psychrometricConstant.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _latentHeat.Name = "latentHeat";
                                            _latentHeat.Description = "latent heat of vaporisation; STICS L";
                                            _latentHeat.MaxValue = 3;
                                            _latentHeat.MinValue = 2;
                                            _latentHeat.DefaultValue = -1D;
                                            _latentHeat.Units = "MJ kg-1";
                                            _latentHeat.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _slopeVapourPressure.Name = "slopeVapourPressure";
                                            _slopeVapourPressure.Description = "slope of the saturation vapour pressure curve; STICS delt or deltat";
                                            _slopeVapourPressure.MaxValue = 100;
                                            _slopeVapourPressure.MinValue = 0;
                                            _slopeVapourPressure.DefaultValue = -1D;
                                            _slopeVapourPressure.Units = "mbar degC-1";
                                            _slopeVapourPressure.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _saturationDeficit.Name = "saturationDeficit";
                                            _saturationDeficit.Description = "saturation vapour pressure deficit; STICS dsat";
                                            _saturationDeficit.MaxValue = 100;
                                            _saturationDeficit.MinValue = 0;
                                            _saturationDeficit.DefaultValue = -1D;
                                            _saturationDeficit.Units = "mbar";
                                            _saturationDeficit.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _saturationVapourPressure.Name = "saturationVapourPressure";
                                            _saturationVapourPressure.Description = "saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)";
                                            _saturationVapourPressure.MaxValue = 200;
                                            _saturationVapourPressure.MinValue = 0;
                                            _saturationVapourPressure.DefaultValue = -1D;
                                            _saturationVapourPressure.Units = "mbar";
                                            _saturationVapourPressure.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _extraterrestrialRadiation.Name = "extraterrestrialRadiation";
                                            _extraterrestrialRadiation.Description = "daily extraterrestrial radiation; STICS rgex";
                                            _extraterrestrialRadiation.MaxValue = 60;
                                            _extraterrestrialRadiation.MinValue = 0;
                                            _extraterrestrialRadiation.DefaultValue = -1D;
                                            _extraterrestrialRadiation.Units = "MJ m-2 d-1";
                                            _extraterrestrialRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _solarDeclination.Name = "solarDeclination";
                                            _solarDeclination.Description = "solar declination";
                                            _solarDeclination.MaxValue = 0.5;
                                            _solarDeclination.MinValue = -0.5;
                                            _solarDeclination.DefaultValue = -1D;
                                            _solarDeclination.Units = "rad";
                                            _solarDeclination.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _insolationFraction.Name = "insolationFraction";
                                            _insolationFraction.Description = "relative insolation fraction; STICS fracinsol";
                                            _insolationFraction.MaxValue = 1;
                                            _insolationFraction.MinValue = 0;
                                            _insolationFraction.DefaultValue = -1D;
                                            _insolationFraction.Units = "";
                                            _insolationFraction.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _netLongwaveRadiation.Name = "netLongwaveRadiation";
                                            _netLongwaveRadiation.Description = "net outgoing longwave radiation; STICS Rglo";
                                            _netLongwaveRadiation.MaxValue = 30;
                                            _netLongwaveRadiation.MinValue = 0;
                                            _netLongwaveRadiation.DefaultValue = -1D;
                                            _netLongwaveRadiation.Units = "MJ m-2 d-1";
                                            _netLongwaveRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _netRadiation.Name = "netRadiation";
                                            _netRadiation.Description = "net radiation; STICS rnetpen, protocol NETRAD";
                                            _netRadiation.MaxValue = 40;
                                            _netRadiation.MinValue = -20;
                                            _netRadiation.DefaultValue = -1D;
                                            _netRadiation.Units = "MJ m-2 d-1";
                                            _netRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }