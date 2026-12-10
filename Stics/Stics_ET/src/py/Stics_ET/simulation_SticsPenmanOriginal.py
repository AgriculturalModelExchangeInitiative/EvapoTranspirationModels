from . import SticsPenmanOriginalComponent
import pandas as pd
import os

def simulation(datafile, vardata, params, init):
    rep = os.path.dirname(datafile)
    out = os.path.join(rep, 'output.csv')
    df = pd.read_csv(datafile, sep = ";")

    # inputs values
    t_meanTemperature = df[vardata.loc[vardata["Variables"]=="meanTemperature","Data columns"].iloc[0]].to_list()
    t_vapourPressure = df[vardata.loc[vardata["Variables"]=="vapourPressure","Data columns"].iloc[0]].to_list()
    t_dayOfYear = df[vardata.loc[vardata["Variables"]=="dayOfYear","Data columns"].iloc[0]].to_list()
    t_globalRadiation = df[vardata.loc[vardata["Variables"]=="globalRadiation","Data columns"].iloc[0]].to_list()
    t_windSpeed = df[vardata.loc[vardata["Variables"]=="windSpeed","Data columns"].iloc[0]].to_list()

    #parameters
    atmosphericPressure = params.loc[params["name"]=="atmosphericPressure", "value"].iloc[0]
    prescribeLatentHeat = params.loc[params["name"]=="prescribeLatentHeat", "value"].iloc[0]
    latentHeatPrescribed = params.loc[params["name"]=="latentHeatPrescribed", "value"].iloc[0]
    latitude = params.loc[params["name"]=="latitude", "value"].iloc[0]
    angstromA = params.loc[params["name"]=="angstromA", "value"].iloc[0]
    angstromB = params.loc[params["name"]=="angstromB", "value"].iloc[0]
    albedo = params.loc[params["name"]=="albedo", "value"].iloc[0]

    #initialization

    #outputs
    output_names = ["psychrometricConstant","latentHeat","slopeVapourPressure","saturationDeficit","saturationVapourPressure","extraterrestrialRadiation","solarDeclination","insolationFraction","netLongwaveRadiation","netRadiation","potentialEvapotranspiration"]

    df_out = pd.DataFrame(columns = output_names)
    for i in range(0,len(df.index)-1):
        meanTemperature = t_meanTemperature[i]
        vapourPressure = t_vapourPressure[i]
        dayOfYear = t_dayOfYear[i]
        globalRadiation = t_globalRadiation[i]
        windSpeed = t_windSpeed[i]
        psychrometricConstant,latentHeat,slopeVapourPressure,saturationDeficit,saturationVapourPressure,extraterrestrialRadiation,solarDeclination,insolationFraction,netLongwaveRadiation,netRadiation,potentialEvapotranspiration= SticsPenmanOriginalComponent.model_sticspenmanoriginal(atmosphericPressure,meanTemperature,prescribeLatentHeat,latentHeatPrescribed,vapourPressure,latitude,dayOfYear,globalRadiation,angstromA,angstromB,albedo,windSpeed)

        df_out.loc[i] = [psychrometricConstant,latentHeat,slopeVapourPressure,saturationDeficit,saturationVapourPressure,extraterrestrialRadiation,solarDeclination,insolationFraction,netLongwaveRadiation,netRadiation,potentialEvapotranspiration]
    df_out.insert(0, 'date', pd.to_datetime(df.year*10000 + df.month*100 + df.day, format='%Y%m%d'), True)
    df_out.set_index("date", inplace=True)
    df_out.to_csv(out, sep=";")
    return df_out