using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Events;

public class TitleScreenView : MonoBehaviour
{
    private TMP_FontAsset font;
    private CanvasGroup fade;
    private RectTransform backdrop;
    private float age;
    private static readonly Color Ink = new Color(.025f,.055f,.075f);
    private static readonly Color Teal = new Color(.35f,.95f,.83f);
    private static readonly Color Gold = new Color(1f,.8f,.38f);

    RectTransform Box(Transform parent,string name,float x,float y,float w,float h)
    {
        var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);
        r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    Image Panel(Transform parent,string name,float x,float y,float w,float h,Color color)
    {
        var r=Box(parent,name,x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return image;
    }
    TMP_Text Label(Transform parent,string text,float x,float y,float w,float h,float size,Color color)
    {
        var r=Box(parent,text,x,y,w,h);var label=r.gameObject.AddComponent<TextMeshProUGUI>();
        label.font=font;label.text=text;label.fontSize=size;label.color=color;label.alignment=TextAlignmentOptions.TopLeft;label.raycastTarget=false;return label;
    }
    Button Action(Transform parent,string text,float x,float y,float w,float h,UnityAction action,bool primary=false)
    {
        var image=Panel(parent,text,x,y,w,h,primary?Gold:new Color(.035f,.11f,.14f,.94f));image.raycastTarget=true;
        var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
        var colors=button.colors;colors.highlightedColor=new Color(.65f,1f,.92f);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.4f,.8f,.7f);button.colors=colors;
        var label=Label(image.transform,text,18,0,w-36,h,primary?25:20,primary?Ink:new Color(.88f,.96f,.95f));label.alignment=TextAlignmentOptions.MidlineLeft;
        button.onClick.AddListener(()=>{GameAudio.Play(GameSound.Click);action();});return button;
    }
    public void Build(TMP_FontAsset titleFont,Sprite scenery,UnityAction play,UnityAction levels,UnityAction controls,UnityAction sound,UnityAction quit, UnityAction continueMission = null)
    {
        font=titleFont;
        foreach(Transform child in transform)Destroy(child.gameObject);
        fade=gameObject.AddComponent<CanvasGroup>();fade.alpha=0f;
        // A fixed design canvas scales uniformly to fit any display aspect ratio.
        var art=Panel(transform,"Scenery",0,0,1280,720,Color.white);
        art.rectTransform.anchorMin=Vector2.zero;art.rectTransform.anchorMax=Vector2.one;art.rectTransform.offsetMin=art.rectTransform.offsetMax=Vector2.zero;
        art.sprite=scenery;art.preserveAspect=true;
        var fit=art.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=scenery!=null?scenery.rect.width/scenery.rect.height:2f;
        backdrop=art.rectTransform;backdrop.localScale=Vector3.one*1.08f;
        var shade=Panel(transform,"Night tint",0,0,1280,720,new Color(.025f,.06f,.09f,.3f));shade.rectTransform.anchorMin=Vector2.zero;shade.rectTransform.anchorMax=Vector2.one;shade.rectTransform.offsetMin=shade.rectTransform.offsetMax=Vector2.zero;
        var layout=Box(transform,"Title Layout",0,0,1280,720);layout.anchorMin=layout.anchorMax=new Vector2(.5f,.5f);layout.pivot=new Vector2(.5f,.5f);layout.anchoredPosition=Vector2.zero;
        layout.gameObject.AddComponent<TitleLayoutFit>();
        Panel(layout,"Menu shade",0,0,560,720,new Color(.015f,.04f,.06f,.94f));
        Panel(layout,"Gold rule",72,77,64,4,Gold);
        var kicker=Label(layout,"A WORLD RECLAIMED BY MAGIC",72,100,440,28,17,Teal);kicker.characterSpacing=2f;
        var top=Label(layout,"8-BIT",66,137,470,104,72,new Color(.95f,.98f,.93f));top.fontStyle=FontStyles.Bold;
        var bottom=Label(layout,"RUNNER",64,208,480,128,88,Gold);bottom.fontStyle=FontStyles.Bold;
        Label(layout,"Run the ruins. Find the source.",72,323,440,38,22,new Color(.77f,.86f,.86f));
        var first=Action(layout,"PLAY  >",72,389,410,60,play,true);
        Action(layout,"LEVEL SELECT",72,461,410,49,levels);
        Action(layout,"CONTROLS",72,522,199,49,controls);
        Action(layout,"SOUND",283,522,199,49,sound);
        if (continueMission != null)
        {
            Action(layout,"CONTINUE MISSION",72,583,280,44,continueMission);
            Action(layout,"QUIT",364,583,118,44,quit);
        }
        else Action(layout,"QUIT",72,583,410,44,quit);
        Panel(layout,"Showcase heading shade",612,305,590,52,new Color(.015f,.055f,.07f,.8f));
        Label(layout,"THREE CLASSES. ONE HIDDEN TRUTH.",622,320,610,36,21,Gold);
        Sprite ranger=null,fighter=null,swordsman=null;
        var r=Resources.Load<RangerAnimationSet>("RangerAnimationSet");if(r!=null&&r.idle.Length>0)ranger=r.idle[0];
        var f=Resources.Load<FighterAnimationSet>("FighterAnimationSet");if(f!=null&&f.idle.Length>0)fighter=f.idle[0];
        var s=Resources.Load<SwordsmanAnimationSet>("SwordsmanAnimationSet");if(s!=null&&s.idle.Length>0)swordsman=s.idle[0];
        var sprites=new[]{ranger,fighter,swordsman};var names=new[]{"RANGER","FIGHTER","SWORDSMAN"};var roles=new[]{"PRECISION","POWER","REACH"};
        for(int i=0;i<3;i++)
        {
            float x=622+i*196;
            var card=Panel(layout,names[i]+" Showcase",x,371,178,235,new Color(.015f,.055f,.07f,.85f));
            Panel(card.transform,"Accent",0,0,178,3,i==1?Gold:Teal);
            var portrait=Panel(card.transform,"Character",21,20,136,138,Color.white);portrait.sprite=sprites[i];portrait.preserveAspect=true;
            var name=Label(card.transform,names[i],4,169,170,27,18,Color.white);name.alignment=TextAlignmentOptions.Center;
            var role=Label(card.transform,roles[i],4,202,170,23,13,Teal);role.alignment=TextAlignmentOptions.Center;
        }
        Panel(layout,"Showcase footer shade",612,622,590,40,new Color(.015f,.055f,.07f,.8f));
        Label(layout,"3 MAIN LEVELS  /  A SECRET DUNGEON TO DISCOVER",622,630,600,30,16,new Color(.88f,.94f,.9f));
        Label(layout,"A / D  MOVE     SPACE  JUMP     J  ATTACK",72,660,1100,24,14,new Color(.7f,.82f,.82f));
        if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(first.gameObject);
    }
    void Update()
    {
        age+=Time.unscaledDeltaTime;
        if(fade!=null)fade.alpha=Mathf.Clamp01(age/.45f);
        if(backdrop!=null)backdrop.anchoredPosition=new Vector2(Mathf.Sin(age*.13f)*10f,Mathf.Sin(age*.1f)*5f);
    }
}

public class TitleLayoutFit : MonoBehaviour
{
    void LateUpdate()
    {
        var parent=(RectTransform)transform.parent;
        float scale=Mathf.Min(parent.rect.width/1280f,parent.rect.height/720f);
        transform.localScale=Vector3.one*scale;
    }
}

