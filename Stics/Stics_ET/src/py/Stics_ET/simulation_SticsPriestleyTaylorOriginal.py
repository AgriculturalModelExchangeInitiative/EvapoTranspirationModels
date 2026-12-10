from . import SticsPriestleyTaylorOriginalComponent
import pandas as pd
import os

def simulation(datafile, vardata, params, init):
    rep = os.path.dirname(datafile)
    out = os.path.join(rep, 'output.csv')
    df = pd.read_csv(datafile, sep = ";")

    # inputs values
    t_meanTemperature = df[vardata.loc[vardata["Variables"]=="meanTemperature","Data columns"].iloc[0]].to_list()
    t_globalRadiation = df[vardata.loc[vardata["Variables"]=="globalRadiation","Data columns"].iloc[0]].to_list()

    #parameters
    atmosphericPressure = params.loc[params["name"]=="atmosphericPressure", "value"].iloc[0]
    albedo = params.loc[params["name"]=="albedo", "value"].iloc[0]
    latentHeat = params.loc[params["name"]=="latentHeat", "value"].iloc[0]
    transmissionCoefficient = params.loc[params["name"]=="transmissionCoefficient", "value"].iloc[0]
    netLongwaveConstant = params.loc[params["name"]=="netLongwaveConstant", "value"].iloc[0]
    alphaPT = params.loc[params["name"]=="alphaPT", "value"].iloc[0]

    #initialization

    #outputs
    output_names = ["psychrometricConstant","slopeVapourPressure","netRadiationEquivalentEvaporation","equilibriumEvaporation","potentialEvapotranspiration"]

    df_out = pd.DataFrame(columns = output_names)
    for i in range(0,len(df.index)-1):
        meanTemperature = t_meanTemperature[i]
        globalRadiation = t_globalRadiation[i]
        psychrometricConstant,slopeVapourPressure,netRadiationEquivalentEvaporation,equilibriumEvaporation,potentialEvapotranspiration= SticsPriestleyTaylorOriginalComponent.model_sticspriestleytaylororiginal(atmosphericPressure,meanTemperature,globalRadiation,albedo,latentHeat,transmissionCoefficient,netLongwaveConstant,alphaPT)

        df_out.loc[i] = [psychrometricConstant,slopeVapourPressure,netRadiationEquivalentEvaporation,equilibriumEvaporation,potentialEvapotranspiration]
    df_out.insert(0, 'date', pd.to_datetime(df.year*10000 + df.month*100 + df.day, format='%Y%m%d'), True)
    df_out.set_index("date", inplace=True)
    df_out.to_csv(out, sep=";")
    return df_out