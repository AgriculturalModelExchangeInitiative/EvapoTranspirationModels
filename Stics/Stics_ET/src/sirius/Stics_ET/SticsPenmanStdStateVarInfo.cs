
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                                {
                                    public class SticsPenmanStdStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPenmanStdStateVarInfo()
                                        {
                                            SticsPenmanStdStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanStdState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanStdState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }