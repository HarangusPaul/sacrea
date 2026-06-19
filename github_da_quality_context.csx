<?xml version="1.0" encoding="UTF-8"?>
<conceptualSchema version="TJ0.4">
	<context>
		<object id="EDA_GENERATOR">EDA_GENERATOR</object>
		<object id="Titanic_EDA_to_Prediction">Titanic_EDA_to_Prediction</object>
		<object id="Youtube-Channel-Analytics">Youtube-Channel-Analytics</object>
		<object id="Data-Analysis-Portfolio">Data-Analysis-Portfolio</object>
		<object id="CoachAI">CoachAI</object>
		<object id="RetroFit">RetroFit</object>
		<object id="DataAnalysisOlympic">DataAnalysisOlympic</object>
		<object id="FreeCodeCamp-DataAnalysis-With-Python">FreeCodeCamp-DataAnalysis-With-Python</object>
		<object id="telecom_customer_intelligence_hub">telecom_customer_intelligence_hub</object>
		<object id="BigData-Analysis">BigData-Analysis</object>
		<attribute id="A1" name="Has automated tests (A1)"/>
		<attribute id="A2" name="Has CI configured (A2)"/>
		<attribute id="A3" name="Has README with usage instructions (A3)"/>
		<attribute id="A4" name="Has at least one tagged release (A4)"/>
		<attribute id="A5" name="Has multiple contributors, 3 or more (A5)"/>
		<attribute id="A6" name="Uses Python as main language (A6)"/>
		<attribute id="A7" name="Is educational / demo / EDA project (A7)"/>
		<attribute id="A8" name="Is moderately popular, stars 50+ (A8)"/>
	</context>
	<diagram title="A1: Has automated tests">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A1</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A2: Has CI configured">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A2</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A3: Has README with usage instructions">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A3</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A4: Has at least one tagged release">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A4</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A5: Has multiple contributors">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>CoachAI</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A5</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A6: Uses Python as main language">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>RetroFit</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A6</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A7: Is educational / demo / EDA project">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A7</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>RetroFit</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
	<diagram title="A8: Is moderately popular (stars 50+)">
		<concept id="top">
			<position x="0" y="0"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<concept id="yes">
			<position x="-70" y="-100"/>
			<objectContingent>
				<objectRef>Titanic_EDA_to_Prediction</objectRef>
				<objectRef>Data-Analysis-Portfolio</objectRef>
				<objectRef>CoachAI</objectRef>
				<objectRef>RetroFit</objectRef>
			</objectContingent>
			<attributeContingent>
				<attributeRef>A8</attributeRef>
			</attributeContingent>
		</concept>
		<concept id="no">
			<position x="70" y="-100"/>
			<objectContingent>
				<objectRef>EDA_GENERATOR</objectRef>
				<objectRef>Youtube-Channel-Analytics</objectRef>
				<objectRef>DataAnalysisOlympic</objectRef>
				<objectRef>FreeCodeCamp-DataAnalysis-With-Python</objectRef>
				<objectRef>telecom_customer_intelligence_hub</objectRef>
				<objectRef>BigData-Analysis</objectRef>
			</objectContingent>
			<attributeContingent/>
		</concept>
		<concept id="bottom">
			<position x="0" y="-200"/>
			<objectContingent/>
			<attributeContingent/>
		</concept>
		<edge from="top" to="yes"/>
		<edge from="top" to="no"/>
		<edge from="yes" to="bottom"/>
		<edge from="no" to="bottom"/>
	</diagram>
</conceptualSchema>
