using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;

public class ads_go : MonoBehaviour {
	private BannerView bannerView;
	private InterstitialAd interstitial;
	private RewardBasedVideoAd rewardBasedVideo;
	private RewardedAd rewardedAd;
	private GameObject Rew;
	private string appId = "ca-app-pub-6436467533024044~7761439018";

	private string adUnitIdBanner = "ca-app-pub-6436467533024044/2984303799";
	private string adUnitIdInter = "ca-app-pub-6436467533024044/7632805871";
	private string adUnitIdReward = "ca-app-pub-6436467533024044/8236630470";

	private int paramReward;
	void Start () {


		DontDestroyOnLoad(this.gameObject);

		MobileAds.Initialize(appId);
		
		if (PlayerPrefs.GetInt("no_ads") != 1)
		{
			this.RequestBanner();
		}

		rewardBasedVideo = RewardBasedVideoAd.Instance;
		rewardBasedVideo.OnAdRewarded += HandleRewardBasedVideoRewarded;
		
		// LOAD INTERSTITIAL AD
		if (PlayerPrefs.GetInt("noads") != 1) RequestInterstitial();
		
		RequestRewardBasedVideo();
		bannerView.Show();
		Application.LoadLevel("menu");
	}
	

	void Update () {
		if (transform.position.y == 1 ) {
			if (this.interstitial.IsLoaded() && PlayerPrefs.GetInt("noads") != 1 ) {
				this.interstitial.Show();
				RequestInterstitial();
			}
			transform.position = new Vector3 (0, 0, 0);
		}

		if (transform.position.y == 2) {
			if (rewardBasedVideo.IsLoaded ()) {
				rewardBasedVideo.Show ();
				RequestRewardBasedVideo();
			}
			transform.position = new Vector3 (0, 0, 0);
		}
	}

	void ShowInterstitial()
	{
		if (PlayerPrefs.GetInt("no_ads") != 1)
		{
			if (this.interstitial.IsLoaded() && PlayerPrefs.GetInt("noads") != 1)
			{
				this.interstitial.Show();
				RequestInterstitial();
			}
		}
	}
	
	void ShowRewarded(int param)
	{
		// 3 - menu chest
		// 1 - GetIt extra time
		// 2 - receive x2 coins
		//
		paramReward = param;
		
		if (rewardBasedVideo.IsLoaded ()) {
			rewardBasedVideo.Show ();
			RequestRewardBasedVideo();
		}
	}

	void ShowBanner()
	{
		if (PlayerPrefs.GetInt("noads") != 1)
		{
			bannerView.Show();
		}
	}

	void HideBanner()
	{
		if (PlayerPrefs.GetInt("noads") != 1){
			bannerView.Hide();
			RequestBanner();
		}
	}
	
	private void RequestBanner()
	{
		this.bannerView = new BannerView(adUnitIdBanner, AdSize.Banner, AdPosition.Bottom);
		AdRequest request = new AdRequest.Builder().Build();
		bannerView.LoadAd(request);
		bannerView.Hide();
		
	}
	private void RequestInterstitial()
	{
		this.interstitial = new InterstitialAd(adUnitIdInter);
		AdRequest request = new AdRequest.Builder().Build();
		this.interstitial.LoadAd(request);

	}
	private void RequestRewardBasedVideo()
	{
		// Create an empty ad request.
		AdRequest request = new AdRequest.Builder().Build();
		// Load the rewarded video ad with the request.
		this.rewardBasedVideo.LoadAd(request, adUnitIdReward);
	}
	
	
	public void HandleRewardBasedVideoRewarded(object sender, Reward args)
	{
		
		// 3 - menu chest
		// 1 - GetIt extra time
		// 2 - receive x2 coins
		//
		
		if (paramReward == 3)
		{
			GameObject.Find("GUI").SendMessage("SetGold", 5000);
			GameObject.Find("GUI").SendMessage("GoldEffect");
			GameObject.Find("b_video").transform.position = new Vector3(0,9999,9999);
		}
		
		if (paramReward == 1)
		{
			GameObject.Find("_MainSystem").transform.position = Vector3.up;
		}
		
		if (paramReward == 2)
		{
			GameObject.Find("_MainSystem").transform.position = Vector3.up*5;
		}

		paramReward = 0;
	}
/*
	public void HandleUserEarnedReward(object sender, Reward args)
	{
		// 3 - menu chest
		// 1 - GetIt extra time
		// 2 - receive x2 coins
		//

		if (paramReward == 3)
		{
			GameObject.Find("GUI").SendMessage("SetGold", 5000);
			GameObject.Find("GUI").SendMessage("GoldEffect");
			Destroy(GameObject.Find("b_video"));
		}

		if (paramReward == 1)
		{
			GameObject.Find("_MainSystem").transform.position = Vector3.up;
		}

		if (paramReward == 2)
		{
			GameObject.Find("_MainSystem").SendMessage("Reward2x");
		}

		paramReward = 0;
	}*/
}
