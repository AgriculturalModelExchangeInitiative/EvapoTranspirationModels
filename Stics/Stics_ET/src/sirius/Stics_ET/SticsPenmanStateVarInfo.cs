
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenman.DomainClass
                                {
                                    public class SticsPenmanStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPenmanStateVarInfo()
                                        {
                                            SticsPenmanStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }