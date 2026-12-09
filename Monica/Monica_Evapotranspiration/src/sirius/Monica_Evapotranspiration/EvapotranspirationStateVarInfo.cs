
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityEvapotranspiration.DomainClass
                                {
                                    public class EvapotranspirationStateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _surface_water_storage = new VarInfo();
                                        static VarInfo _soil_moisture = new VarInfo();

                                        static EvapotranspirationStateVarInfo()
                                        {
                                            EvapotranspirationStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "EvapotranspirationState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "EvapotranspirationState";}
                                        }

                                        public static  VarInfo surface_water_storage
                                        {
                                            get { return _surface_water_storage;}
                                        }

                                        public static  VarInfo soil_moisture
                                        {
                                            get { return _soil_moisture;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _surface_water_storage.Name = "surface_water_storage";
                                            _surface_water_storage.Description = "Simulates a virtual layer that contains the surface water";
                                            _surface_water_storage.MaxValue = -1D;
                                            _surface_water_storage.MinValue = 0;
                                            _surface_water_storage.DefaultValue = 0;
                                            _surface_water_storage.Units = "mm";
                                            _surface_water_storage.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _soil_moisture.Name = "soil_moisture";
                                            _soil_moisture.Description = "soil moisture array";
                                            _soil_moisture.MaxValue = -1D;
                                            _soil_moisture.MinValue = -1D;
                                            _soil_moisture.DefaultValue = -1D;
                                            _soil_moisture.Units = "m3/m3";
                                            _soil_moisture.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

                                        }

                                    }
                                }